# Discover the Human Body — AR Anatomy Book

An Android augmented-reality anatomy book. Three printed pages are registered as Vuforia image targets; pointing the phone at a page makes a matching 3D model rise off the paper, with tappable organ hotspots, narration and a quiz.

Built with **Unity 6000.6.7f1**, **URP**, **Vuforia Engine 11.4.4** and the **Input System**.

## The three chapters

| Page | Vuforia target | Model | Organs |
|---|---|---|---|
| 1 | `02_digestive_system` | Digestive system | 6 |
| 2 | `03_human_heart` | Heart cutaway | 5 |
| 3 | `04_skeletal_system` | Full skeleton | 4 |

## Features

- **Scan-only AR** — models stay hidden until the printed page is actually tracked; no preview fallback.
- **Organ hotspots** — tap a marker or chip to open a learning sheet (function, description, fact) and play narration.
- **Gestures** — drag to orbit, pinch to zoom, tap to select, reset pose.
- **18 voiceovers** — a chapter intro plus one clip per organ.
- **Quiz** — 8 questions across all three systems, with scoring and a saved best score.
- **Progress** — chapters and visited organs persist in `PlayerPrefs`.

## Repository layout

```
VR/                     Unity project (open this folder in Unity Hub)
  Assets/
    Scripts/            AR, UI, audio, data and core app code
    Resources/          Models, data JSON, UI sprites, voiceovers
    StreamingAssets/    Vuforia database (VR.dat / VR.xml)
    Scenes/             ARLearningScene.unity
book/                   Printable book generator and PDF
pic/                    Source illustrations used by the book and image targets
docs/                   Progress log and assignment brief
Builds/                 (not committed) Android build output
```

## Open and run

1. Install **Unity 6000.6.7f1** with Android Build Support.
2. Add the Vuforia Engine package. The project expects `com.ptc.vuforia.engine` **11.4.4**; the vendor `.tgz` is not committed because of its size and licence. Install it from the Vuforia developer portal or your PTC account.
3. Open the `VR/` folder in Unity Hub and load `Assets/Scenes/ARLearningScene.unity`.
4. Build for Android (ARM64, minSdk 29) and install on a device with a rear camera.

## Print the book

```bash
python book/build_book.py
```

This regenerates `book/Discover-the-Human-Body.pdf` (A4, 5 pages: cover, three chapter pages, printing notes). Print at 100% scale — do not "fit to page", or Vuforia tracking will degrade.

## Regenerating narration

`tools/generate_voiceovers.py` calls the Cartesia TTS API. Provide the key through the `CARTESIA_API_KEY` environment variable; never commit it.

## Credits

- 3D models: [grab3d](https://grab3d.com/) (CC0).
- Voiceover audio generated with Cartesia Sonic.
- Vuforia Engine © PTC Inc., used under the Vuforia developer licence and **not redistributed** in this repository.

## Known limitations

- The heart mesh is ~400k triangles and heavy for low-end phones.
- On-page tracking quality depends on print scale and lighting.
- The skeletal model is a single mesh; organ selection uses anchor hotspots rather than per-organ geometry.
