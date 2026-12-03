# APK Size Budget & Reduction Plan

**Measured:** 2026-12-03, `Builds/ARAnatomy.apk` — 89,245,055 bytes (85.1 MiB), the v1.0.0 release build.
**Repo:** https://github.com/kamohelomokhethi137/ar-anatomy-book (commit `f3b2ced`).
**Goal:** keep the app small while adding chapters. Budget target: **~2 MB per new chapter**, APK target **≤ 60 MB** for the current 3 chapters.

## Where things stand

- The app is finished and was marked. Scope: 3 chapters (digestive, heart, skeletal), 15 organ hotspots, 18 voiceovers, 8-question quiz, 5-page printable book.
- Verified on device before this phase: menu reads "0 of 3 chapters", library cards no longer overlap, the heart and skeletal pages track and anchor their models. The 07:49 APK (thumbnail + 8-question quiz fixes) was built but never installed because the phone disconnected.
- The phone `10HD1G0A26003J8` was disconnected; Unity was closed; **Unity MCP is no longer in the tool catalog**.
- Local-only notes (`HANDOFF.md`, `PROJECT_STATUS.md`, `docs/PROGRESS.md`, `docs/previews/`) were removed from the public repo, so they are excluded locally and not pushed.
- Next work: apply the size levers below, then add chapters at ~2.5 MB each.

---

## 1. Where the 89 MB goes

Compressed size inside the APK (zip entries):

| Component | Compressed | Raw | Notes |
|---|---:|---:|---|
| `lib/arm64-v8a/libVuforiaEngine.so` | 17.05 MB | 33.18 MB | fixed floor |
| `lib/arm64-v8a/libil2cpp.so` | 16.43 MB | 62.16 MB | shrinks with stripping |
| `assets/bin/Data/Managed/Metadata` | 12.07 MB | 12.07 MB | shrinks with stripping |
| `lib/arm64-v8a/libunity.so` | 9.55 MB | 21.67 MB | fixed floor (stripEngineCode already on) |
| heart mesh asset | 7.96 MB | 12.65 MB | `human-heart-cutaway` |
| skeleton mesh asset | 7.63 MB | 12.46 MB | `human-skeleton` |
| `classes.dex` | 6.35 MB | 6.35 MB | Vuforia + AndroidX + Unity |
| `libc++_shared.so` | 0.39 MB | 1.23 MB | |
| `unity default resources` | 0.77 MB | 3.60 MB | |
| rest (textures, audio, shaders, res) | ~10 MB | — | |

Serialized object types (uncompressed):

| Type | Size | Detail |
|---|---:|---|
| Mesh | 25.66 MB | heart 12.65, skeleton 12.46, everything else < 0.5 |
| Texture2D | 10.58 MB | see below |
| ComputeShader | 3.14 MB | URP |
| Shader | 0.93 MB | 81 shaders |
| Cubemap | 0.50 MB | |
| Font | 0.38 MB | |

Textures worth naming:

| Texture | Size | Used? |
|---|---:|---|
| `GroundPlaneReference` 2048² | 2.38 MB | **no** (Vuforia Ground Plane demo) |
| `MidAirReference` 2048² | 2.38 MB | **no** (Vuforia Mid Air demo) |
| `Reticle` 2048² | 2.38 MB | **no** (Ground Plane reticle) |
| `LiberationSans SDF Atlas` 1024² | 1.00 MB | TMP default font |
| `digestive-system_body_basecolor` | 0.60 MB | yes |
| `heart_basecolor` | 0.60 MB | yes |
| `chapter_*` thumbnails 640² | 0.17 MB each | yes, already ASTC |

**No win in the native libs:** `libVuforiaEngine.so`, `libil2cpp.so` and `libunity.so` only have `.gnu_debuglink`; no `.symtab` or `.debug_*` sections. They are already stripped.

---

## 2. Current settings (what to change)

| Setting | Current | Target | Where |
|---|---|---|---|
| Mesh Compression (all 3 FBX) | **Off** (`meshCompression: 0`) | **High** | FBX Inspector → Model, or `ModelImporter.meshCompression` |
| Managed Stripping Level | **default** (`{}`) | **High** | Player → Android → Other Settings |
| IL2CPP Code Generation | **default / Speed** (`{}`) | **Optimize Size** | same panel (release config) |
| Strip Engine Code | on | keep | same panel |
| Target Architectures | ARM64 only (`2`) | keep | same panel |
| Audio sample rate | 44100 override | **22050** | AudioClip Inspector |
| Audio channels | stereo (`forceToMono: 0`) | **mono** | AudioClip Inspector |
| Audio compression | Vorbis, quality 1 | Vorbis, quality ~40 | AudioClip Inspector |
| TMP atlas | 1024² | **512²** | `LiberationSans SDF` asset |
| Vuforia reference textures | 2048² | **64²** via postprocessor | see 3.4 |
| `maxSimultaneousImageTargets` | 1 | keep 1 | `Assets/Resources/VuforiaConfiguration.asset` |

---

## 3. Ranked levers

### 3.1 Mesh Compression = High — ~7 MB
`meshCompression: 0` on `human-heart-cutaway-light.fbx`, `human-skeleton-light.fbx`, `digestive-system-light.fbx`. High compression is fine for these organic meshes; it only quantises vertex data.
```csharp
var mi = (ModelImporter)AssetImporter.GetAtPath(path);
mi.meshCompression = ModelImporterMeshCompression.High;
mi.SaveAndReimport();
```
Also turn off `importBlendShapes`, `importCameras`, `importLights`, `importVisibility` (currently `1`) — free, small.

### 3.2 Decimate the heart — ~4–5 MB
The heart is ~400k triangles and 12.65 MB on its own. Decimate to **~120k** tris in Blender (Decimate modifier, collapse, keep UVs/normals), re-export `human-heart-cutaway-light.fbx`, keep the prefab and organ anchors unchanged (anchors are bounds fractions, so they survive). Visual check at phone scale before committing.

### 3.3 Managed Stripping High + Optimize Size — ~8 MB
Player Settings → Android → Other Settings:
- Managed Stripping Level: **High**
- IL2CPP Code Generation: **Optimize Size**

Then rebuild and test AR tracking, organ taps and narration. If Vuforia/TMP reflection breaks, add a `link.xml` preserving `Vuforia` and `TMPro` types (only what the log says is missing).

### 3.4 Cap Vuforia demo textures — ~7 MB
Those three 2048² textures are only used by the Ground Plane / Mid Air stages, which this app does not use. They are package assets, so do **not** edit them; override their import with an editor postprocessor:
```csharp
// Assets/Editor/VuforiaTextureSlimmer.cs
class VuforiaTextureSlimmer : AssetPostprocessor {
    void OnPreprocessTexture() {
        if (!assetPath.Contains("com.ptc.vuforia.engine")) return;
        if (!(assetPath.Contains("GroundPlaneReference") ||
              assetPath.Contains("MidAirReference") ||
              assetPath.Contains("Reticle"))) return;
        var ti = (TextureImporter)assetImporter;
        ti.maxTextureSize = 64;
        ti.SaveAndReimport();
    }
}
```
Verify at runtime that image-target tracking is unaffected (it does not use those materials).

### 3.5 Audio 22 kHz mono — ~1 MB
The 18 WAVs are 14.2 MB on disk, Vorbis-imported at 44.1 kHz stereo. Set sample rate override 22050, force mono, quality ~40. Keep `DecompressOnLoad`.

### 3.6 TMP atlas 512² — ~0.7 MB
`Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset` → atlas 512×512. Check the largest text sizes (60 px result title) still look clean.

### 3.7 R8/minify the dex — ~2–3 MB (medium risk)
Add `Assets/Plugins/Android/mainTemplate.gradle` with `minifyEnabled true` and keep Vuforia's consumer ProGuard rules. Test on device; revert if Vuforia fails to initialise.

### Estimated result
- 3.1 + 3.3 + 3.5 + 3.6 → **~65 MB**
- adding 3.2 + 3.4 → **~54–58 MB**
- floor before models is ~45 MB (Vuforia 17 + Unity 9.6 + code/metadata ~14 + dex ~4).

---

## 4. Growth budget (adding chapters)

Measured/expected cost per new chapter:

| Asset | Budget |
|---|---:|
| Optimised model (≈120k tris, High compression) | 1.5–2 MB |
| Narration (chapter + organs) | 0.15–0.25 MB |
| Thumbnail (ASTC 640²) | 0.17 MB |
| Textures (base colour, 1024² ASTC) | 0.6 MB |
| **Total** | **~2.5 MB** |

- 10 chapters ≈ **70 MB** with the optimisations above.
- Beyond ~12–15 chapters, move chapter assets to **Addressables** groups (bundled or downloadable). Keep the first 3 chapters embedded so the app works offline when marked.
- Enforce the budget with a build check: fail if the APK exceeds a threshold or a single mesh exceeds ~3 MB.

---

## 5. Re-measuring (no Unity needed)

```bash
# top-level buckets, compressed vs raw
python -c "
import zipfile,collections
z=zipfile.ZipFile('Builds/ARAnatomy.apk')
def b(n):
    p=n.split('/')
    if n.startswith('lib/'): return '/'.join(p[:3])
    if n.startswith('assets/bin/Data/'):
        r=p[3:]; return 'assets/bin/Data/'+('/'.join(r[:2]) if r else '')
    return p[0]
d=collections.defaultdict(lambda:[0,0])
for i in z.infolist():
    k=b(i.filename); d[k][0]+=i.compress_size; d[k][1]+=i.file_size
for k,v in sorted(d.items(),key=lambda x:-x[1][0])[:20]:
    print('%-55s %8.2f MB comp %8.2f raw'%(k[:55],v[0]/1048576,v[1]/1048576))
"

# per-object breakdown (UnityPy 1.25.4 is installed)
python -c "
import UnityPy,collections
env=UnityPy.load('Builds/ARAnatomy.apk')
t=collections.Counter(); c=collections.Counter()
for o in env.objects: t[o.type.name]+=o.byte_size; c[o.type.name]+=1
for k,v in t.most_common(12): print('%-20s %8.2f MB %5d'%(k,v/1048576,c[k]))
"
```

Native lib check:
```powershell
$re="C:\Program Files\Unity\Hub\Editor\6000.6.7f1\Editor\Data\PlaybackEngines\AndroidPlayer\NDK\toolchains\llvm\prebuilt\windows-x86_64\bin\llvm-readelf.exe"
& $re -S libVuforiaEngine.so | Select-String "debug|symtab"
```

---

## 6. Verification checklist after optimising

- [ ] APK installs and launches on `10HD1G0A26003J8`.
- [ ] All three pages still track (print at 100%, good light).
- [ ] Heart and skeleton look correct after compression/decimation (no crushed normals or holes).
- [ ] Organ hotspots still land on the right parts (anchors are bounds fractions).
- [ ] Narration still plays and is intelligible at 22 kHz mono.
- [ ] Quiz, library thumbnails and menu unaffected.
- [ ] Record the new APK size and repeat the per-bucket table in this doc.

## 7. Guardrails

- Do not edit scripts under `VR/Assets` while an Android build is running.
- Do not hand-edit scene/prefab YAML; use the Unity editor (MCP or UI).
- Keep `VR/Library`, `VR/Temp` and `Builds/` out of git.
- Test each lever in isolation so a regression can be attributed.
