# Tap on Time

▶️ **[Play the WebGL demo](https://ahsan-rana007.github.io/Tap-on-Time/)**

A fast, timing-based hyper-casual tap game built in Unity. Players tap at the right moment to turn and keep their character on course, chasing a higher score before a mistimed tap ends the run.

## Gameplay / Features

- One-tap timing gameplay with turn control and speed-rush handling (`Controller`)
- Score and best-score tracking with a fail panel and retry flow (`UiManager`)
- 2D trigger-based course/obstacle detection
- Mobile hyper-casual GUI and sound effects
- AdMob banner, interstitial and rewarded ads integrated via an `AdManager`

## Tech Stack

- Unity 2021.3.12f1
- C#
- Google Mobile Ads (AdMob)
- TextMesh Pro / uGUI

## Project Structure

- `Assets/Scripts/` — controller, plane, UI, audio and ad logic
- `Assets/Scenes/` and `Assets/New Scene.unity` — game scenes
- `Assets/Sounds/`, `Assets/GUI Mobile Hyper-Casual/` — audio and UI assets
- `Packages/manifest.json` — package dependencies

## Getting Started

1. Clone this repository.
2. Open the project folder in Unity Hub using the Unity version listed above (or a compatible newer 2021/2022 LTS release).
3. Let Unity import the assets and resolve packages from `Packages/manifest.json`.
4. Open the main scene listed in the project structure and press Play in the Editor.
5. For a device build, switch the platform in Build Settings (Android is the primary target for these mobile projects) and build as usual.

## Notes

- AdMob / Unity Ads / Google API identifiers in this repository were replaced with placeholders (for example `YOUR_ADMOB_APP_ID`); add your own IDs before publishing a build.
