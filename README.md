# Checkered

> **From a grid of colors, a material for a 3D game.**
>
> The tool that gives the levels of the STUDIO MeowToon games their look.

![.NET](https://img.shields.io/badge/.NET-8-blue)
![Phase](https://img.shields.io/badge/Phase-1-blue)
![Version](https://img.shields.io/badge/version-v0.1.0-orange)
[![License](https://img.shields.io/badge/license-MIT-green.svg)](LICENSE)

![The window of the tool](http://i.imgur.com/DsJxSME.png)

---

## In half a minute

1. **What it is.** A tool that makes a picture from a grid. The cells have two
   colors, one after the other, and their corners are moved by chance.
2. **What it is for.** The picture is put on a 3D model as its material.
3. **Two ways to use it.** A window on Windows, and a command with no window.
4. **What is true today.** The two ways work side by side. The code is not yet
   in step with the rules of the family. See "Where it stands today".

![A 3D model with a picture of the tool on it](http://i.imgur.com/DH7UXYn.png)

---

## The way a picture is made

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {'primaryColor': '#EEF0F4', 'primaryBorderColor': '#343A4A', 'primaryTextColor': '#343A4A', 'lineColor': '#343A4A', 'secondaryColor': '#FFE0C2', 'tertiaryColor': '#FBD0D5'}}}%%
flowchart TB
    classDef normal fill:#EEF0F4,stroke:#343A4A,color:#343A4A
    classDef here fill:#FFE0C2,stroke:#F7893B,color:#343A4A
    classDef yes fill:#CFF0D6,stroke:#343A4A,color:#343A4A

    CUT["Cut<br/>the face into a grid of cells"]:::normal
    SWING["Swing<br/>the corners, by chance"]:::here
    FILL["Fill<br/>the cells with the colors"]:::normal
    LAYER["Put<br/>the upper layer on it, half clear"]:::normal
    PICTURE["The picture"]:::yes

    CUT --> SWING --> FILL --> LAYER --> PICTURE
```

---

## How to use it

### With the window

Put in the values, and press the white button.

### With the command

```sh
dotnet run --project Texture.CLI -- recipes/tropika.json out
```

1. The first name is a file of values in JSON. The second is the folder for the
   pictures. Each item of the file gives one `png`.
2. The same `seed` gives the same picture, each time.
3. With `tile`, the edges go together when the picture is put side by side.
4. `recipes/tropika.json` has 9 materials, for the levels of `Tropika`.

---

## Where it stands today

State on 2026-12-24.

| No. | What | Result |
| --- | --- | --- |
| 1 | The window, `Texture.Win64` | works on Windows. Not run again on this day |
| 2 | The command, `Texture.CLI`, run with `dotnet test Texture.CLI.Tests` | 22 passed, 0 failed |
| 3 | The first tests, `TextureTest` | they need Windows. Not run on this day |
| 4 | `Tests~/ConventionTests`, the rules of the family | 97 passed, 9 failed: 794 places in the code are not in step |

---

## The papers

| No. | File | What it holds |
| --- | --- | --- |
| 1 | [CLAUDE.md](CLAUDE.md) | How the agent works here |
| 2 | [HANDOFF.md](HANDOFF.md) | Where things stand, and the next move |
| 3 | [ROADMAP.md](ROADMAP.md) | The phases |
| 4 | [TASKLIST.md](TASKLIST.md) | The open work |
| 5 | [docs/standard](docs/standard) | The rules for words and code, the same in the whole family |

---

## License

`Checkered` is open source, under the MIT License. The full text is in
[LICENSE](LICENSE). Version 0.1.0 and all before it went out under the General
Public License, version 2.0.
