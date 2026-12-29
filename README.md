# Un-Pixel Your Planets

A client plugin for Space Engineers 1. Planets look sharp from space, without setting Voxel quality to Extreme.

![Xandros without and with the plugin](docs/xandros.jpg)

## What it does

The game makes a planet's ground cells larger with distance. On High they are 1 km wide from about 50 km away, and 2 km from about 100 km.
From space that looks like big blurry pixels, and small shapes like dunes and canyons disappear.

This plugin keeps the cells at 256 m up to 400 km away. The ground near you keeps your own Voxel quality setting.

- Works on all planets, vanilla and modded.
- Changes only the picture on your PC. Nothing is needed on the server, and other players see no change.
- No game files are changed and nothing is patched: it sets the game's own detail ranges.

## Pictures

Same place, same graphics settings (Voxel quality High), plugin off and on:

![Vaelthar](docs/vaelthar.jpg)
![Vaelthar, close](docs/vaelthar-close.jpg)
![Xandros, close](docs/xandros-close.jpg)
![Torkel](docs/torkel.jpg)

![EarthLike](docs/earthlike.jpg)

How much you see depends on the planet: rough, colourful planets gain most, EarthLike's canyons get clearer, Mars gains a little, and small
moons look almost the same because the game already draws them finely.

The first planets are Vaelthar, Xandros and Torkel from The Destiny Universe server.

## Settings

Open the plugin's settings in Pulsar:

- **Sharper planets from far away**: on or off.
- **Detail**: 512 m (light), 256 m (recommended) or 128 m (heavy). With the game's Voxel quality on Low, 512 m is always used.

## Performance

FPS on one PC at 2560 x 1440, Voxel quality High:

| View | Without | 512 m | 256 m | 128 m |
|---|---|---|---|---|
| EarthLike from space | 263 | 244 | 206 | not tested |
| Vaelthar from space | 257 | not tested | 187 | 112 |
| Xandros from space | 259 | not tested | 186 | not tested |
| Torkel from space | 261 | not tested | 200 | not tested |

Near the ground the cost is small (Vaelthar: 104 FPS without, 99 at 256 m). A flight from space down to EarthLike had no frame over 50 ms.

The game can stutter for some seconds while the finer ground loads.

## Install

In Pulsar's plugin list, search for **Un-Pixel Your Planets** and enable it. It runs on Pulsar Legacy (.NET Framework); Interim is not tested yet.

## Bugs

Open an issue here and add your game log and Pulsar's `info.log`.

## License

[MIT](LICENSE)
