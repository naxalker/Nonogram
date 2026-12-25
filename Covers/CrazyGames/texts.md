# CrazyGames: texts and files for the submission

The name has to match the covers and the menu logo. The texts are in English.

## Files

| Field | File |
|---|---|
| Game files | everything inside `Builds/CrazyGames/Nonogram_1.0.0` (`Build` and `StreamingAssets`) |
| Landscape cover 1920×1080 | `landscape_1920x1080.png` |
| Portrait cover 800×1200 | `portrait_800x1200.png` |
| Square cover 800×800 | `square_800x800.png` |
| Landscape preview video | `preview_landscape.mp4` |
| Portrait preview video | `preview_portrait.mp4` |

## Name
Nonogram: Japanese Puzzle

## Description
Something is hiding in every grid. A fox? A dragon? A juicy burger? Follow the numbers, fill the squares one by one and watch a colorful pixel picture come to life!

Nonogram: Japanese Puzzle is a cozy picture logic game for a quick break or a long quiet evening. Start with tiny doodles you can crack in a minute, then take on big pictures that will really make you think. That moment when the last square clicks into place never gets old.

There are 200 pictures to uncover, from 5×5 doodles to big 20×20 grids, and everything you solve goes into your own gallery. Can you earn three stars for each one? Come back every day for a new daily puzzle with a hint as a reward, and pick one of four color themes to match your mood.

Never tried a nonogram before? Your very first picture will show you how it works. Which one will you uncover first?

## How to play
The numbers beside each row and above each column tell you how many squares in a row to fill. "5" means five filled squares in a row. "2 3" means a group of two and a group of three, with at least one empty square between them.

Mark the squares that must be empty with a cross. You have three hearts, and each mistake costs one. If you get stuck, use a hint.

## Controls
Computer:
- Left mouse button: fill a square, drag to fill several
- Right mouse button: put a cross
- Mouse wheel: zoom in and out, hold it down to move the grid

Phone or tablet:
- Tap or swipe: fill squares or put crosses
- Buttons below the grid: switch between filling and crosses

## Settings
- Engine: Unity
- Category: Puzzle
- Tags: nonogram, picross, logic, brain, pixel, relaxing, mouse, 1 player
- Orientation on mobile: portrait
- Progress save: the CrazyGames data module (without it the game cannot save)
- Languages: English, Russian, Spanish, Portuguese, German, French, Turkish

## Before Full Launch
Ads are off during Basic Launch, so the ad buttons are hidden. For Full Launch set `IsRewardedSupported` to true for CrazyGames in `PluginYourGamesService.cs` and build again.
