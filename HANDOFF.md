# AR Anatomy Handoff

## Objective
- Three-chapter AR anatomy book: **Digestive System, Human Heart, Skeletal System**.
- Models appear **only while the printed page is tracked** (no preview/3D fallback).
- Library layout must not overlap or clip.
- Narration for every chapter and organ.
- Verify on a real Android device; use Unity MCP for Unity edits.

## Current status (2026-12-03 ~08:00)
- **Unity editor:** closed (no Unity process running). Last editor work was the 07:49 build.
- **Device:** disconnected from USB. Last seen as `10HD1G0A26003J8` (V2204, Android 12).
- **APK on disk:** `Builds/ARAnatomy.apk` — 07:49, 89,245,055 bytes. Built successfully after the thumbnail and quiz fixes.
- **Installed on device:** the 07:37 build (89,229,753 bytes), which passed the on-device checks listed below.
- **Git:** project committed and pushed to https://github.com/kamohelomokhethi137/ar-anatomy-book (`main`).
- **Console:** no compile errors, only CS0618 obsolete-API warnings and MCP websocket noise.

## Verified on device (07:37 build)
- Main menu: badge reads **"0 of 3 chapters explored"**; three buttons render correctly.
- Library: three cards (Digestive, Heart, Skeletal) stack at 300 px height with no overlap or clipping.
- Heart page: printed page tracked → **"PAGE TRACKED"**, heart model anchored on the page, organ chips visible.
- Skeletal page: tracked → skeleton model anchored on the page.
- Scan-only behaviour works: before tracking the model is hidden and the "Point the camera at the page" card is shown.

## Changes made in the final pass (in the 07:49 APK, not yet device-checked)
1. `VR/Assets/Resources/UI/chapter_skeletal.png` import fixed to **Sprite (Single)**; it previously imported as Default, so `Resources.Load<Sprite>` failed and the library showed a "03" placeholder.
2. `QuizScreen` now uses all **8** questions (`QuestionCount = 8`), guaranteeing skeletal coverage.
3. `MainMenuScreen` initial progress label changed from "0 of 2" to "0 of 3 chapters explored".

## Earlier session work (already in both builds)
- `anatomy_data.json`: three chapters and 8 questions; skeletal chapter uses `04_skeletal_system`, `Models/SkeletalSystem`, scale 0.171, yaw 0.
- `VR/Assets/Resources/Models/SkeletalSystem.prefab` created from the grab3d FBX; 18 voiceovers including 5 skeletal clips.
- Preview mode removed from `ARPresenter` and `ARScreen`; `OpenChapter` no longer takes a preview flag.
- `UIEntrance` waits one frame before capturing its target position; library card stagger removed to stop layout fights.
- `AppSettings.ResetProgress` includes `skeletal`.
- `ImageTarget_SkeletalSystem` added to the scene via Unity MCP (duplicate of the heart target, `mTrackableName` set to `04_skeletal_system`).
- Book regenerated to 5 pages with a "Three systems…" cover and a skeletal chapter page.

## Known issues / risks
1. Latest APK is built but **not installed** — phone disconnected.
2. Skeletal thumbnail and 8-question quiz are unverified on device (editor confirmed the sprite resolves).
3. Heart mesh ~400,000 triangles — heavy but runs.
4. On-page tracking quality depends on print scale and lighting; test with the printed book.
5. Gradle can fail on a locked `libc++_shared.so` in `Gradle/unityLibrary/build/intermediates/cxx/.../obj/arm64-v8a`; delete that folder and rebuild.
6. `VR/Packages/com.ptc.vuforia.engine-11.4.4.tgz` is **not committed** (138 MB, over GitHub's limit and PTC-licensed). Reinstall Vuforia 11.4.4 to open the project.
7. CS0618 warnings remain (obsolete `FindFirstObjectByType` / `FindObjectsByType` overloads) — non-blocking.

## TODO / next steps
- [ ] Reconnect the phone; `adb install -r Builds/ARAnatomy.apk`.
- [ ] Confirm the skeletal card thumbnail and an 8-question quiz on device.
- [ ] Print the 5-page book at 100% and re-check tracking for all three pages.
- [ ] Optional: decimate the heart mesh, lower audio quality, clear CS0618 warnings.
- [ ] Package the submission (book PDF, APK, Unity project zip) for Google Classroom.

## Files touched
- `VR/Assets/Resources/Data/anatomy_data.json`
- `VR/Assets/Resources/UI/chapter_skeletal.png` (+ import settings)
- `VR/Assets/Resources/Models/SkeletalSystem.prefab`
- `VR/Assets/Art/Models/SkeletalSystem/human-skeleton-light.fbx`
- `VR/Assets/Resources/Audio/VoiceOvers/chapter_skeletal.wav`, `skeletal_*.wav`
- `VR/Assets/Scripts/AR/ARPresenter.cs`
- `VR/Assets/Scripts/UI/Screens/ARScreen.cs`
- `VR/Assets/Scripts/UI/Screens/LibraryScreen.cs`
- `VR/Assets/Scripts/UI/Screens/MainMenuScreen.cs`
- `VR/Assets/Scripts/UI/Screens/QuizScreen.cs`
- `VR/Assets/Scripts/UI/UIEntrance.cs`
- `VR/Assets/Scripts/Core/AppShell.cs`
- `VR/Assets/Scripts/Core/AppSettings.cs`
- `book/build_book.py`, `book/Discover-the-Human-Body.pdf`
- `tools/generate_voiceovers.py`

## Useful commands
```powershell
# Unity SDK adb (preferred; PATH adb is old v1.0.40)
$adb="C:\Program Files\Unity\Hub\Editor\6000.6.7f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe"
& $adb devices
& $adb install -r "C:\Users\user\OneDrive\Desktop\unity\AR-Anatomy\Builds\ARAnatomy.apk"
& $adb shell screencap -p /sdcard/s.png
& $adb pull /sdcard/s.png C:\Users\user\OneDrive\Desktop\unity\AR-Anatomy\problems\s.png

# Rebuild book
python book/build_book.py

# Regenerate narration (key from env; never commit it)
$env:CARTESIA_API_KEY="..."
python tools/generate_voiceovers.py chapter_skeletal skeletal_skull skeletal_ribcage skeletal_spine skeletal_pelvis

# Validate anatomy JSON
python -c "import json; d=json.load(open('VR/Assets/Resources/Data/anatomy_data.json',encoding='utf-8-sig')); print([(c['id'],c['pageNumber'],len(c['organs'])) for c in d['chapters']], len(d['quiz']))"
```

## Constraints / reminders
- Vuforia target names from `VR/Assets/StreamingAssets/Vuforia/VR.xml`: `02_digestive_system`, `03_human_heart`, `04_skeletal_system` (and unused `human`) — never invent names.
- Unity MCP for Unity edits; no hand-editing Unity YAML/prefab/scene internals.
- Input System only (`UnityEngine.InputSystem`), not legacy `Input`.
- Preserve FBX root rotations; apply visual rotation on `ModelRoot`.
- Do not edit scripts under `VR/Assets` while a Unity player build is running.
- The original nested `VR/.git` (private repo `VR-2026-12-02_18-07-18`) was moved to `C:\Users\user\OneDrive\Desktop\unity\AR-Anatomy-VR-git-backup` so the whole project could live in one repository.
