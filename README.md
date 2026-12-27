# QuestShade-CameraLite

**QuestShade-CameraLite** is an unofficial, modified version of [QuestShade](https://github.com/MonkeOnYT-glitch/QuestShade) by MonkeOnYT. It has one goal: keep the shaders you know and make the in-game camera faster on Quest 3.

- **Same shaders:** the looks, presets and ReShade imports from QuestShade 2.2.3 are all here
- **Faster camera:** it only draws while you can see its screen, runs at a lower frame rate, and backs off when the game slows down
- **Recording is off by default:** turn it on with Camera > Allow recording + streaming. Photos always work
- **Updates only when you want them:** it tells you when a new CameraLite is out, and you press Update to get it. It never installs the official version

Requires BoneLib. Remove any other QuestShade DLL and `QuestShadeUpdater.dll` before installing.

All credit for the original mod goes to MonkeOnYT. Please don't report CameraLite problems to them. Based on QuestShade 2.2.3, modified in December 2026.

## Camera optimizations

- **Draws only when you can see it:** the camera picture is made only while one of its screens is in your view
- **Gives way to the game:** it skips a turn right after a slow frame, for one turn at most
- **Lower camera frame rates:** 20 fps by default, at most 15 when not held, and 12 or 8 when the game struggles
- **Glow and blur switch off sooner** on the camera screen when the game struggles
- **Reused textures and buffers:** the camera screen's effects keep one set of textures instead of asking for about a dozen each time, and photos and overlay text reuse their buffers
- **Capped camera screen size:** 1280x720 at most, 512x288 by default. Photos are still 1080p
- **Videos ease off too:** when the game falls far behind (under about 57 fps at 120 Hz), a 60 fps video goes on at 30 fps until it ends. Turn off dynamic performance to keep 60
- **Recording is opt-in:** videos and livestreams are off until you switch on Camera > Allow recording + streaming

The camera modes and their BoneMenu settings are all still there.

### Performance

Recording draws the level a second time, so **heavier maps make the framerate drop more while you record**. Measured on one Quest 3 at 120 Hz, with 60 fps videos, before videos could ease off to 30:

- Void G114, shadows on: about 57-82 fps while recording
- A much heavier map: about 29-44 fps while recording, about 70 fps without the camera

If it drops too much, set Camera > Camera settings > Video fps to 30.

## Updates

When the game starts, CameraLite asks GitHub once if there is a new release and tells you. Nothing is downloaded until you press **Update** in BoneMenu > QuestShade-CameraLite, then restart BONELAB.

- The version you had is kept in `UserData/QuestShade/Backup/QuestShade-previous.dll`. To go back, copy it over `Mods/QuestShade.dll`
- To stop it from looking: More > Look for updates at start, or `CheckLiteUpdates = false` in `QuestShade.ini`
- 2.2.2-lite.1 doesn't have this yet, so update from that one by hand

## Contributors

- [MonkeOnYT](https://github.com/MonkeOnYT-glitch): created the original [QuestShade](https://github.com/MonkeOnYT-glitch/QuestShade)
- [d3adlight](https://github.com/d3adlight): CameraLite project lead, Quest 3 testing and releases
- Claude (Anthropic's AI model): wrote the camera optimizations with d3adlight

CameraLite is unofficial. MonkeOnYT is credited for the original mod and isn't involved in this version.

## A note to MonkeOnYT

Hey! Thanks for making QuestShade, it's an awesome mod. CameraLite keeps your shaders and makes the in-game camera lighter on Quest 3. It was made with help from Claude (AI), and it's under the same GPL-3.0 license with the full source here.

- It still uses your online services: the player count, shared presets, the ban list and DLSS 5. If you don't want that, say so and they'll be taken out
- If you'd rather it didn't have QuestShade in its name, that can change too
- You're welcome to use any of the camera changes in QuestShade

\- d3adlight
## About QuestShade

ReShade for BONELAB on Quest, plus a camera you can grab and film with.

## Features

- Colour grading, bloom, vignette, sharpening, grain, chromatic aberration, fisheye, CRT and scanlines
- 12 built-in presets, a preset editor in the headset, and a public preset browser
- Imports ReShade presets (drop the .ini in `UserData/QuestShade/ReShade/`)
- Eye adaptation, brighter dark maps, lamp, flashlight and sun shadows
- A physical camera with hand, selfie, first person, helmet, chest, police bodycam and third person modes
- Photos and videos (with game audio and mic) go straight to your Quest gallery. In CameraLite videos and livestreams are off until you switch on Camera > Allow recording + streaming
- Optional: DLSS 5 on finished videos and photos. **This one sends them to a server, it is not local.** It is off until you turn it on, and your normal clip is kept

## Install

- Remove every other QuestShade DLL from `Mods` (also copies like `QuestShade (2).dll`), and `QuestShadeUpdater.dll` from `Plugins`: it would replace CameraLite with the official version
- Quest: copy the `Mods` folder from the zip into `/sdcard/MelonLoader/com.StressLevelZero.BONELAB/`
- QS Extras isn't in the CameraLite zip. The official one works next to it

Needs BoneLib. Everything is in BoneMenu under QuestShade-CameraLite. On the camera, tap the trigger for a photo and hold it to record (once recording is allowed).

## QS Extras

Its own mod, from the official QuestShade release, with its own page: BoneMenu > QS Extras. Blood in any colour or with your own textures, glowing Nullbodies, slow-mo, clouds, wet floors, flashlight beams, hurt effects and hiding your own body. Its settings are in `UserData/QuestShade/Extras.ini`.

Clouds, wet floors, hurt effects, the flashlight boost and the slow-mo picture effects are drawn by QuestShade, the rest also works without it.

## DLSS 5 (optional, off by default)

BoneMenu > QuestShade-CameraLite > DLSS 5 (new). A Quest can't run DLSS 5, so a PC does it: QuestShade sends your clip to our server, the server runs it through DLSS 5 and sends it back. The new file lands in your gallery next to the normal one, with `-DLSS5` at the end of its name.

- Nothing is sent unless you turn it on. While it is on, every new video and photo is sent by itself (turn off "Send new ones by itself" to choose each one)
- Works on videos up to 30 minutes and on photos
- Since 2.0.44 small 3D data goes with every clip: how far away things are and where the camera, hands, guns, NPCs and players in the shot are. The server uses it for exact motion and to take away shadows that can't be real. It only runs while you record or take a photo with DLSS 5 on. Off: `Send3DData = false` under `[DLSS5]` in QuestShade.ini
- If the server PC is off, the page says so and shows a **Queue for later** button. Queued clips send themselves when it's back
- No daily limit per person. The server works on up to three videos at once, the rest wait their turn
- The free Cloudflare plan in the middle has a daily limit for everybody together. If it is ever used up, the page says when it resets, and clips that send themselves wait for that
- Videos come back in 1080p: the server first makes them bigger with normal DLSS, then DLSS 5 works on the bigger picture
- Looks: Normal (natural, the usual one), Realistic (soft real-life light and skin), Faithful, Natural, Strong and Extreme
- "Don't reconstruct face lighting" (off by default): the server finds faces and gives them back the game's own light. The rest of the picture still gets DLSS 5
- Strength goes from 0 to 200%, 100% is normal for the look you picked
- Photos: "Delete normal photo when done" (More DLSS 5 settings, off by default) keeps only the DLSS 5 one, to save storage. Videos always keep both
- Small files by default that look the same as lossless ones. Lossless is under More DLSS 5 settings, about 5 times bigger and much slower to get back
- Videos travel in four pieces at a time, and the finished part already comes back while the rest is still being made
- The clip goes through a relay that stores nothing. The server deletes it after you got it back. All it keeps is a 5 character code made from your internet address, to count how many people use it. Thousands of addresses share each code, so it can't be traced back to you
- It changes finished clips only, not what you see in the headset, and it gives no fps
- It can make things up: faces, light and small details may not look exactly like the game
- The server is one PC. If it is off, the page says so and everything else keeps working

This isn't made or supported by NVIDIA. NVIDIA's own files (`nvngx_dlssnr.dll` for DLSS 5, `nvngx_dlss.dll` for the 1080p step) aren't in this repository. The server is in `dlss5/server`, the relay in `dlss5/relay`.

## Thanks

- perseval-BLR's DLSS5-Video-Converter and DLSS5-Feeder, which showed how to run DLSS 5 on a video
- GravWarden's BONELAB Cinematic Camera, for the idea of using a real item as the camera body
- The reshade-shaders and SweetFX authors, whose colour shaders are ported here
- BoneLib

## Building

- Shaders: `Unity.exe -batchmode -nographics -projectPath unity -executeMethod BuildBundles.Build -quit` (Unity 2021.3.16f1)
- Mod: `dotnet build QuestShade.csproj -c Release -p:QSTarget=Quest -p:QSStore=true`

## License

GPL-3.0. See LICENSE.
