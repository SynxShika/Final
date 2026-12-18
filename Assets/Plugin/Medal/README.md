# Medal Auto-Clipping for Unity

Saves clips and screenshots from your game through the Medal desktop recorder's local auto-clipping API.
Enhance your game with Medal's auto-clipping features, allowing players to capture and share their best moments effortlessly.

## Requirements

- Unity 6 (6000.0) or newer
- A public key and an event ID for each event, created in the [Medal Developer Portal](https://medal.tv/portal/docs/auto-clipping)

Players will need to have the Medal desktop recorder installed and running on their machine, with **Settings → Auto Clipping** enabled, for these requests to work.

## Setup

Open **Edit → Project Settings → Medal** and paste your public key. It is saved in `Assets/Resources/MedalSettings.asset`, outside this package folder, so package updates never overwrite it.

The public key identifies your game to Medal. It is not a secret: it is sent only to the Medal app on the player's machine and is meant to be included in your build.

## Usage

```csharp
using MGI.Medal;

var medal = new MedalClient(); // uses the key from Project Settings → Medal
// or pass a key yourself: new MedalClient("<your public key>")

// 30 s clip: 15 s before the event, 15 s after.
MedalResult result = await medal.SaveClip(1, "Boss defeated", durationSeconds: 30, captureDelayMs: 15000);
if (!result.ClipScheduled)
    Debug.LogWarning($"Medal did not save a clip: {result.errorCode}");

await medal.SaveScreenshot(2, "Photo mode");
```

`eventId` and `eventName` must match the ones you set in the portal.

## Results

| `ErrorCode` (`errorCode` string) | Meaning |
|---|---|
| `None` with `success == true` | Accepted. Check `ClipScheduled`. |
| `InactiveGame` (`INACTIVE_GAME`) | Medal has no eligible recording. Start recording your game, or use the Early Access screen-recording test for an editor or development build. Nothing was saved. |
| `UnsupportedCategory` (`UNSUPPORTED_CATEGORY`) | The event is not in Medal's game database yet on this build. Wait for the event's Early Access step to show Live, then restart Medal. |
| `InvalidModel`, `InvalidEvent` (`INVALID_MODEL`, `INVALID_EVENT`) | A required body field is missing or malformed. |
| `MissingGameId` (`MISSING_GAME_ID`) | Medal could not identify the game from publicKey. The header may be missing, malformed or unrecognised, or the key lookup may have failed. |
| `ConnectionFailed` (`CONNECTION_FAILED`) | Medal is not running on this machine. |

## Samples

Set your public key in **Project Settings → Medal**, open `Samples/MedalSample.unity`, select the `MedalClipButton` object, enter your event ID and event name, then press Play with Medal running and click **Save Medal clip**.

The Samples folder is optional; delete it if you don't need it.

## Folder layout

```
Assets/MGI/Medal/
  README.md
  Editor/
    MGI.Medal.Editor.asmdef    assembly MGI.Medal.Editor (Editor only)
    MedalSettingsProvider.cs   Project Settings → Medal page
  Runtime/
    MGI.Medal.asmdef           assembly MGI.Medal
    MedalClient.cs             client + MedalResult
    MedalSettings.cs           settings asset
  Samples/
    MGI.Medal.Samples.asmdef   assembly MGI.Medal.Samples
    MedalClipButton.cs         sample on-screen button that saves a clip
    MedalSample.unity          sample scene
```
