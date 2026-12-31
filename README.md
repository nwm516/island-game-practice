# Island Game Practice

Small Godot experiments I'm using to learn C#, before I build a photography game set on an island.

I started on 28 December 2026 with experience in Java, TypeScript, React, and Python, but none in C# or Godot. This isn't a game yet. Each experiment is one small piece that the game will need later.

## The experiments

| Experiment | What happens | What it's for in the game |
|---|---|---|
| [Moving box](moving_box/BoxMover.cs) | A box moves across the screen at a steady speed | An islander walking a route |
| [Camera](moving_box/CameraAimer.cs) | The mouse aims the camera | Framing a photo |
| [Countdown](countdown/Countdown.cs) | A timer runs down on screen, then says time's up | A round ending |
| [Lead zone](moving_box/lead_zone/LeadZone.cs) | The box enters an area, which shows a message and starts a timer | An islander setting off a trap |

## Current State (31.12.2026)
Overlap and Countdown test


https://github.com/user-attachments/assets/c0d4327c-7573-4875-9b75-963b963667b7




## C# and Godot ideas in here

- **Frame-independent movement:** multiplying by `delta`, so speed doesn't depend on the frame rate.
- **Signals as C# events:** subscribing with `+=`, where Java would usually register a listener.
- **Pattern matching:** `is InputEventMouseMotion motion`, much like Java's `instanceof` with a variable.
- **Partial classes:** Godot generates the other half of each script's class.
- **Scenes and nodes:** building behavior by attaching small scripts to nodes, and finding them with `GetNode<T>()`.

## Running it

You'll need the **.NET version of Godot 4.8** and the **.NET 10 SDK**.

1. Clone the repo, then import `project.godot` in Godot.
2. Build the project.
3. Open one of the scenes below and choose **Run Current Scene** (F6).

| Scene | Shows |
|---|---|
| `moving_box/moving_box.tscn` | The moving box and the camera |
| `countdown/countdown.tscn` | The countdown |
| `moving_box/lead_zone/lead_zone.tscn` | The box, camera, and lead zone together |

In the scenes with a camera, press **Esc** to get your mouse back.

## How I'm using AI

I use Claude as a tutor, not as an author. It explains new ideas and shows small examples, often compared with Java. I type all the code myself, change something in each new piece, and explain it back before I move on.

The rules are in [`CLAUDE.md`](.claude/CLAUDE.md), and [a settings file](.claude/settings.json) blocks Claude Code's file-editing tools.

## What's next

One islander, one trap, and a camera that can tell whether the photo caught the moment or caught nothing at all.
