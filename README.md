<p align="center"><img src="icona.png" width="128" alt="Sgr A* in 3D screensaver icon"></p>

# Sgr A* in 3D – Windows screensaver

*The black hole at the centre of the Milky Way, its S stars and their orbits, as a Windows screensaver*

A Windows screensaver built from the scene of [Sgr A* in 3D](https://github.com/EDOKILLER/sgr-a-star-3d): the black hole with hot gas orbiting it, the 39 S stars on their real orbits (Gillessen et al. 2017) with their names, and a camera that slowly circles Sgr A* while zooming between the gas (5 AU) and the stellar orbits (6,500 AU). Everything is to true scale; stars have black-body colours and true radii (Habibi et al. 2017 where measured).

## Features

* A real Windows `.scr` screensaver, compiled on your own PC with the C# compiler that ships with Windows (.NET Framework 4): **nothing to install, no administrator rights**
* The scene runs full screen in Microsoft Edge (or Google Chrome) kiosk mode with a separate profile, from local files: **no Internet needed**
* Closes on the first real mouse movement or key press (Windows `GetLastInputInfo`)
* `sgr_a_sfondo.html`: the same scene as an animated desktop wallpaper for [Lively Wallpaper](https://github.com/rocksdanister/lively) (free, open source)

> **Language note.** Messages and the guide [`LEGGIMI.txt`](LEGGIMI.txt) are in **Italian**; code comments are in Italian.

**Version:** 1.0 (2026-11-26). **Status:** working: tested on Windows 11 on 2026-11-26 (screensaver starts after 5 minutes of inactivity and closes on mouse or keyboard input; animated wallpaper works in Lively Wallpaper). For Ubuntu (GNOME) the screensaver is part of [sgr-a-star-3d](https://github.com/EDOKILLER/sgr-a-star-3d) (`BucoNero3D --salvaschermo`).

## Quick start (Windows 10/11)

1. Download the repository (*Code → Download ZIP*) and extract it.
2. Double-click `installa.bat` (if SmartScreen warns: *More info → Run anyway*). It compiles `salvaschermo.cs` into `%LOCALAPPDATA%\SgrA3DSalvaschermo\SgrA3D.scr`, copies the pages, selects it as your screensaver (5 minutes) and opens the Windows *Screen saver settings*.
3. In that window press *Preview* to try it, choose the minutes in *Wait* and press *OK*.

`prova.bat` shows the installed screensaver at once; `disinstalla.bat` removes it. Log: `%LOCALAPPDATA%\SgrA3DSalvaschermo\salvaschermo.log`.

### Animated wallpaper

Install Lively Wallpaper from its GitHub releases page (https://github.com/rocksdanister/lively/releases; the Microsoft Store listing may switch to a subscription after a 7-day trial), then drag `%LOCALAPPDATA%\SgrA3DSalvaschermo\sgr_a_sfondo.html` into Lively.

### Limits

* Only the main monitor shows the scene; other monitors stay as they are.
* The *Preview* thumbnail inside the settings window stays empty (the full-screen preview works).

## Data sources and acknowledgements

Orbital elements of the S stars: Gillessen et al. 2017, ApJ 837, 30. Stellar parameters of S1, S2, S4, S6, S8, S9, S12: Habibi et al. 2017, ApJ 847, 120. GRAVITY hot spot: GRAVITY Collaboration 2018, A&A 618, L10. Black-body colours from M. Charity, *What color is a blackbody?*

This project is independent and not endorsed by any of these institutions.

## License

BSD 3-Clause License – see [`LICENSE`](LICENSE). Copyright (c) 2026, Edoardo Battistel.
