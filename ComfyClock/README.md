# ComfyClock

*Shows the time as text on your HUD.*

## Features

* Clock text
  * Shows the in-game time of day, the real local time of your computer, or both.
  * Shows either a 12 hour clock (`2:35 PM`) or a 24 hour clock (`14:35`).
  * When both times are shown, each is labeled (`Game` and `Local`) on its own line.
  * Hides together with the rest of the HUD (`Ctrl+F3`).
* Moving the clock
  * Click the clock text and drag it to move it anywhere on the screen.
  * The mouse cursor must be visible to do this, so open the inventory, map, or menu first.
  * The position is saved when the mouse button is released.

## Configuration

All options take effect immediately, without a restart.

| Section   | Key                  | Default          | Description                                           |
| :-------- | :------------------- | :--------------- | :---------------------------------------------------- |
| `_Global` | `isModEnabled`       | `true`           | Globally enable or disable this mod.                  |
| `Clock`   | `clockFormat`        | `TwentyFourHour` | `TwelveHour` or `TwentyFourHour`.                     |
| `Clock`   | `timeSource`         | `GameTime`       | `GameTime`, `LocalTime`, or `Both`.                   |
| `Clock`   | `clockTextColor`     | white            | Color of the clock text.                              |
| `Clock`   | `clockTextFontSize`  | `20`             | Font size of the clock text, from `8` to `64`.        |
| `Clock`   | `clockPanelPosition` | `(0, -10)`       | Offset of the text from the top-center of the screen. |

## Notes

* Client-side only
  * The server and other players do not need this mod.
  * It only reads the game's time of day and changes nothing in the world.
* In-game time
  * The game's day runs from midnight (`00:00`) through sunrise (`06:00`), noon, and sunset (`18:00`).
* Source
  * The `ComfyLib` folder holds helper files copied from `redseiko/ComfyMods`, which is licensed under GPL-3.0.
