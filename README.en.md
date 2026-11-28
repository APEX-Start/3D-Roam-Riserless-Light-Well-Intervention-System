<p align="right">
  <a href="README.md">简体中文</a> ｜ <b>English</b>
</p>

# Riserless Light Well Intervention · Offshore Deployment Demo

**Interactive 3D roaming through an RLWI deployment sequence — Unity 2020.1**

<p>
  <img alt="Unity" src="https://img.shields.io/badge/Unity-2020.1.0f1-000000?style=flat-square&logo=unity&logoColor=white">
  <img alt="C#" src="https://img.shields.io/badge/C%23-7.3-239120?style=flat-square">
  <img alt="IL verified" src="https://img.shields.io/badge/IL%20verified-22%2F22-brightgreen?style=flat-square">
  <img alt="Scope" src="https://img.shields.io/badge/scope-roaming%20module-blue?style=flat-square">
</p>

A real-time 3D walkthrough of an offshore deployment for a **Riserless Light Well Intervention (RLWI)** system:
the heavy-lift vessel comes on station, the intervention stack is lifted over the stern and lowered into the water,
guided onto the subsea wellhead, and the tool string is run through the pressure control head.
The whole scene can be explored in first person, with step-by-step playback.

This repository publishes the **roaming and interaction module** behind that demo
(7 C# scripts / 22 methods, instruction-level verified against the shipped assembly) and the
**01 — Stack Deployment** video. Ship/equipment geometry, textures, animations and third-party
commercial assets are not included.

---

## Demo video — 01 Stack Deployment

<p align="center">
  <a href="https://cdn.jsdelivr.net/gh/APEX-Start/3D-Roam-Riserless-Light-Well-Intervention-System@main/media/01-equipment-deployment.mp4">
    <img src="media/preview-deployment.gif" alt="RLWI stack deployment — demo preview" width="640">
  </a>
</p>

<p align="center">
  <sub>8-second loop above ｜ <b>Click to play the full 56-second video</b> (1280×720, MP4, 12 MB)</sub><br>
  <sub>Backup link: <a href="https://raw.githubusercontent.com/APEX-Start/3D-Roam-Riserless-Light-Well-Intervention-System/main/media/01-equipment-deployment.mp4">GitHub Raw</a> ｜ 1080p60 master available on request</sub>
</p>

**Shot sequence**: vessel on station → deck equipment → stern lift and water entry → subsea approach → stack lowering

---

## What this is

| Item | Details |
|---|---|
| **Demo subject** | A complete offshore deployment sequence for an RLWI system |
| **Presentation** | Real-time Unity 2020.1 scene: heavy-lift vessel, deck process module, subsea wellhead |
| **Interaction** | First-person roaming, bounded volume, virtual-camera cycling, step animation play / reverse / pause |
| **In this repo** | 7 C# roaming scripts, compiled assembly, demo video, source-reconstruction and equivalence docs |

Riserless means **no marine riser is run**: the stack is deployed straight from the vessel to the subsea
wellhead, and the well-control barrier is established by the stack itself. Compared with conventional heavy
workover, this mode is lighter, more modular and faster to deploy — but far more demanding in
**dynamic sealing** and **emergency well isolation**. That is exactly what the 3D demo is meant to make
clear: how the stack goes down, how it lands, and how the tool string passes through under pressure.

> **Why publish only the roaming module**: the geometry and art assets cannot be made public, while
> "walking freely inside a bounded space, switching cameras and replaying operation steps" is the most
> reusable — and hardest to get right — part of this kind of offshore demo. It has no dependency on
> ship- or equipment-specific code.

---

## Operation sequence

An intervention job breaks down into six routine steps and two emergency scenarios.
The demo organises its animations step by step and replays them:

```mermaid
flowchart LR
    subgraph N["Routine sequence"]
        direction LR
        A["01 Stack<br/>deployment"] --> B["02 PCH-ULP<br/>connection"] --> C["03 Line<br/>connection"]
        C --> D["04 Tool-string<br/>run"] --> E["05 LLP<br/>injection"] --> F["06 Chemical<br/>injection"]
    end
    subgraph EM["Emergency"]
        direction LR
        G["07 Emergency<br/>disconnect"] --> H["08 Shear<br/>ball valve"]
    end
    F -. "emergency trigger" .-> G
```

| # | Step | Key actions |
|---|---|---|
| 01 | Stack deployment | Crane lifts the stack off the deck, over the stern, and lowers it into the water along the guide wire |
| 02 | PCH–ULP connection | Pressure control head lands mechanically and locks hydraulically onto the upper BOP valve assembly |
| 03 | Line connection | Hydraulic lines / umbilical connected; surface control and power established |
| 04 | Tool-string run | Wireline / e-line tool string passes through the PCH bore into the well |
| 05 | LLP injection | Chemical injected through the LLP path at the set pressure and rate |
| 06 | Chemical injection | Chemical pump station injects continuously to support wellbore pressure management |
| 07 | Emergency disconnect | Fast release under vessel drift or equipment failure, protecting vessel and crew |
| 08 | Shear ball valve | Wire cut and ball valve closed, isolating the wellbore completely |

> The steps map one-to-one to the operation video clips; only clip **01** is published here.
> The remaining clips will be added as they are prepared.

---

## System composition

Above the waterline the scene shows the vessel and its deck process module; below it sits the well-control stack:

| Assembly | Function | Highlights |
|---|---|---|
| **WCP** well control package | Wellhead pressure barrier and emergency shut-in | Hydraulically actuated, redundant hot-standby PLC |
| **ULP** upper BOP valve assembly | Cuts the wireline and isolates the well | Cuts Φ9 mm wire; 10 MPa seal after shearing |
| **PCH** pressure control head | Dynamic sealing while the tool string moves under pressure | Dual grease static-pressure + mechanical pack-off sealing |
| **Master control station** | Electro-hydraulic control, data acquisition, interlocks | Dual-redundant design covering routine and emergency modes |

**PCH** is the throat of the system: high-pressure sealing grease is continuously injected into the annular gap
between the tool string and the bore, creating a grease barrier whose pressure exceeds the wellbore pressure;
hydraulic pistons then radially pack off the sealing elements. The string moves freely while wellbore fluids
stay downhole. This is what makes the riserless mode possible.

---

## 3D roaming and interaction

<table>
<tr>
<td width="50%"><img src="media/still-01-vessel-on-station.jpg" alt="Vessel on station"></td>
<td width="50%"><img src="media/still-02-deck-equipment.jpg" alt="Deck equipment"></td>
</tr>
<tr>
<td align="center"><sub><b>Vessel on station</b>: heavy-lift vessel arriving in the field</sub></td>
<td align="center"><sub><b>Deck equipment</b>: stack and tools before launch</sub></td>
</tr>
<tr>
<td width="50%"><img src="media/still-03-subsea-approach.jpg" alt="Subsea approach"></td>
<td width="50%"><img src="media/still-04-string-lowering.jpg" alt="Stack lowering"></td>
</tr>
<tr>
<td align="center"><sub><b>Subsea approach</b>: stack closing on the subsea wellhead</sub></td>
<td align="center"><sub><b>Stack lowering</b>: continuing down along the guide wire</sub></td>
</tr>
</table>

What you can do in the scene:

- **First-person roaming** — walk, rise/descend and look around the deck and work area to see how the stack sits relative to the vessel;
- **Bounded volume** — the camera is clamped to the work space, so it cannot clip through the hull or drop into the sea;
- **Camera cycling** — Cinemachine virtual cameras cycle at one key press, from overview to close-up;
- **Step playback** — any operation step can be played, reversed or paused to re-watch a connection or a lowering move;
- **Cursor lock** — the pointer stays locked while roaming; hold `Alt` to release it, and it re-locks on release;
- **Winch coupling** — the drum is torque-driven and linked to motion blur, so the lowering speed reads visually.

### Controls

Every binding below comes from IL disassembly of the shipped assembly, not from guesswork:

| Key | Action | Implemented in |
|---|---|---|
| `W` / `S` (or `↑` / `↓`) | Move forward / back (Unity `Vertical` axis) | `QuanJingCamera` |
| `A` / `D` (or `←` / `→`) | Strafe left / right (`Horizontal` axis) | `QuanJingCamera` |
| **Hold middle mouse** + move | **Look around** (yaw on the camera body, pitch on `HeadObj`) | `QuanJingCamera` |
| `E` | Rise along world Y (frame delta × `sleeps`) | `QuanJingCamera` |
| `Q` | Descend along world Y | `QuanJingCamera` |
| `B` | Cycle Cinemachine virtual cameras | `CameraSwitcher` |
| `J` / `K` / `L` | Animation **play / reverse / pause** (Animator `speed` = `1` / `-1` / `0`) | `AnimationPlayControl` |
| `↑` / `↓` | Wheel torque backward / forward (also active while moving) | `ExampleWheelController` |
| Hold `Left Alt` | Temporarily release the cursor (re-locks on release) | `cursorlockhide` |
| `ESC` | Quit | `SmoothFollow` |

> **Looking around requires holding the middle mouse button** — this is the original behaviour, not a bug.
> Left or right button alone will not rotate the view.

---

## Repository layout

```
.
├── media/                          # demo video and stills
│   ├── 01-equipment-deployment.mp4 # "01 Stack Deployment", 56 s
│   ├── preview-deployment.gif      # 8 s loop, autoplays in README
│   └── still-*.jpg                 # key frames used in the gallery
├── src/                            # roaming module (7 C# scripts)
│   ├── QuanJingCamera.cs           # first-person camera core
│   ├── SmoothFollow.cs             # damped follow camera (ESC to quit)
│   ├── CameraSwitcher.cs           # Cinemachine virtual-camera cycling
│   ├── AnimationPlayControl.cs     # play / reverse / pause
│   ├── cursorlockhide.cs           # cursor lock / release
│   ├── DestroyTimed.cs             # timed destroy
│   └── ExampleWheelController.cs   # wheel torque + motion blur
├── bin/
│   └── RoamingSystem.dll           # compiled from the sources above (7 types only)
├── docs/
│   ├── RECONSTRUCTION.md           # how the sources were rebuilt and verified
│   └── UNITY_SETUP.md              # integrating the scripts into a Unity project
├── README.md                       # 简体中文 (default)
└── README.en.md                    # English
```

---

## Using it in Unity

See [`docs/UNITY_SETUP.md`](docs/UNITY_SETUP.md). In short:

1. Drop the seven `.cs` files from `src/` into your Unity project;
2. Create an empty GameObject with `QuanJingCamera`, put the camera on its **child 0**, and add another
   child as `HeadObj` (handles pitch);
3. Fill in `Min_x/Max_x`, `Min_y/Max_y`, `Min_z/Max_z` for your scene;
4. Tune `sleeps` until the feel is right.

> This project uses Unity's legacy Input Manager (`Input.GetAxis` / `Input.GetKey`).
> If your project uses the new Input System, set `Active Input Handling = Both` in Project Settings,
> or rewrite the input reads.

---

## Implementation notes

### Bounded volume: test the position, then translate

Movement only happens while the camera is inside the horizontal bounds; translation is applied in
**world space**, with the direction taken from child 0:

```csharp
if (transform.position.x <= Max_x && transform.position.x >= Min_x &&
    transform.position.z <= Max_z && transform.position.z >= Min_z)
{
    Vector3 forward = transform.GetChild(0).forward;
    transform.Translate(forward * vertical, Space.World);
    transform.Translate(transform.right * horizontal, Space.World);
}
```

After the move, X, Z and Y are **hard-clamped** by writing directly back to `transform.position`; any
overshoot is set to the boundary value. Even a large single-frame step cannot leave the work area.

### Look: yaw and pitch separated

```csharp
Quaternion yaw   = transform.localRotation * Quaternion.Euler(0f, mouseX, 0f);
Quaternion pitch = HeadObj.transform.localRotation * Quaternion.Euler(-mouseY, 0f, 0f);
```

Yaw rotates the camera body; pitch rotates the `HeadObj` child — the usual "turn the body, tilt the head"
split. `Quaternion.Lerp(a, b, 1f)` with a factor of 1 is equivalent to assigning `b`; the call is kept to
match the original implementation exactly. For damped rotation, replace `1f` with a small factor scaled by
`Time.deltaTime`.

### `sleeps`: the single feel knob

| Quantity | Formula |
|---|---|
| Translation speed | input axis × `Time.deltaTime` × `sleeps` |
| Rotation speed | mouse axis × `sleeps` / 10 |

Increase it to move and turn faster; decrease it for a steadier feel. Rise/descend (`E` / `Q`) uses the same
`sleeps`, so vertical and horizontal motion stay consistent.

### Step animation: one `speed`, three states

```csharp
ani.speed = 1f;   // J  play
ani.speed = -1f;  // K  reverse
ani.speed = 0f;   // L  pause
```

Reverse is not "play again from the start" — it negates the Animator's `speed`, so the clip can be stopped
at any frame and walked backwards. That makes it easy to study a connection or a water entry repeatedly.

---

## Equivalence verification

The sources here were not guessed from documentation. They were produced from the shipped
`Assembly-CSharp.dll` by **IL disassembly → manual reconstruction → recompilation →
instruction-by-instruction comparison**.

| Check | Result |
|---|---|
| Methods compared | **22 / 22 passed** |
| IL instruction sequence | **22 / 22** (byte-level identical) |
| Semantic signature (API calls / field access / literals) | **22 / 22** |
| Field sets and constant defaults | 7 / 7 types |

The key prerequisite is using the **same compiler**: the rebuilt assembly uses **Roslyn 3.4.0** (the version
shipped with Unity 2020.1) with `/optimize+`, against Unity 2020.1 engine assemblies. Other compilers produce
different code generation, though the semantics stay the same.

See [`docs/RECONSTRUCTION.md`](docs/RECONSTRUCTION.md) for the full method, tooling and intermediate results.

### Original assembly fingerprint

```
success02_Data/Managed/Assembly-CSharp.dll
SHA-256 = 86e480caf4f2b1776c9ae35a0d2dbacad8212cafa30784134323d10f14cc97ee
size    = 155648 bytes
```

That assembly also contains AQUAS underwater effects, Unity Post Processing v1 and other third-party
plugins, plus ship/ocean simulation scripts; **none of these are in scope or published here**.

---

## License

**No open-source licence is granted; all rights reserved.** The code is published for reading and study only.
To reuse it in your own project, please contact the author ([@APEX-Start](https://github.com/APEX-Start)) for permission.
