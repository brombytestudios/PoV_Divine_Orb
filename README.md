![PoV Divine Orb](https://cdn.hexium.gg/upload/3522/images/a683fff75d8d9df1b99b3f0d.png)

# PoV Divine Orb

> **Unofficial sub mod** by Valheim_Senfdeckel. It is not part of Path of Valheiman and is not made, supported or endorsed by treextr or by the authors of the other mods it works with.

Unofficial add-on for **Path of Valheiman 6.0.16**, also runs with **7.0.2, 7.1.2, 7.2.1 and 7.3.0 (beta)**: three rare currency items for PoV's loot system.

## Items

- **Divine Orb**: use it on a rare item with all six properties (3 prefixes, 3 suffixes, identified, not unique or corrupted). The item gains a seventh, red "divine" property from 27 possible lines, scaled by item level (×0.6 below level 77, ×0.8 from 77, ×1.0 from 130). Another orb rerolls it. The line stays through upgrades and repairs and fades only when the item is rerolled at the Runic Anvil.
- **Mirror of Kalandra**: copies a weapon, armour piece, shield, ring or belt of any rarity except Legendary (PoV 7.1 and newer) with all properties, sockets, level, quality and divine line. The copy is "Mirrored": no runes, Runic Anvil, enchanting or Divine Orb, and it cannot be copied again. Extremely rare.
- **Corrupted Divine Orb**: doubles one random property and corrupts the item through PoV's own corruption. Only a Mirror can still copy it.

## Drops

- PoV's currency drops (weight 8, from area level 77), blue enemies 0.3 %, gold enemies 1 % (Mirror: 0.01 % per gold enemy).
- All ten bosses, with the same chance as their unique gems (Mirror: a tenth of that).
- The orbs show PoV's unique loot beam. They are not sold or crafted.

## Installation

Install with a mod manager (for example Gale), or put the DLL into `BepInEx/plugins/Valheim_Senfdeckel-PoV_Divine_Orb/`.

**Install on the server and on every player.** Drops are rolled with the local config of whoever rolls them, so keep the config the same everywhere.

## Configuration

`BepInEx/config/senfdeckel.povdivineorb.cfg` (the descriptions in the file are in German for now). The item names are settings (`[Item] Name`, `[Mirror] Name`, `[Corrupted] Name`), as are stack sizes, drop chances, value scaling by level and colours.

## Compatibility

- Requires Path of Valheiman 6.0.16. Works together with [PoV Mirror Well](https://valheim.hexium.gg/mods/Valheim_Senfdeckel/PoV_Mirror_Well) (optional; shared "Mirrored" lock, divine line on reflected rings). The changes of 1.3.2 and 1.3.3 are for PoV 7.1 and newer; these two versions were not run under 6.0.16.
- **Path of Valheiman 7.0.2, 7.1.2, 7.2.1 and 7.3.0 (beta):** use 1.3.3. Version 1.3.1 does not work correctly with PoV 7.1 or newer. PoV 7 recalculates item values when a character is loaded; the mod keeps divine, doubled and inverted values. Install it on the server and on every player **before the first load under PoV 7**. Items copied by PoV's Tear of the Nameless take no orb. PoV 7 is not on Hexium yet, so the dependency still points to 6.0.16; if you play the beta, install PoV 7 yourself.
- **PoV 7.1 and newer:** PoV's Looking-Glass anvil takes no mirrored items, no items with a divine property and no Mirror Well rings (reflected, or still waiting for a choice). The anvil window shows the reason and nothing is used up. Every player needs 1.3.3 for this lock.
- **How 1.3.3 was checked:** automated offline tests against the code of PoV 7.0.2, 7.1.2 and 7.2.1, and it loads without warnings on a local test server and a local test client with PoV 7.2.1. The value protection was checked on a test server, not yet in game. The anvil lock and the changes to the Mirror have not been checked in game. Version 1.3.3 runs on our server since 2026-12-07, first with PoV 7.2.1 and since that evening with PoV 7.3.0; its offline binding tests also pass against the PoV 7.3.0 file.
- **Do not remove the mod once orbs exist in your world.** Valheim deletes items it does not know.

## Credits

- [Path of Valheiman](https://valheim.hexium.gg/mods/treextr/PathOfValheiman) by treextr. This is an **unofficial add-on**, not affiliated with or endorsed by treextr. It ships no Path of Valheiman code or graphics and hooks into PoV at runtime.
- Icons and models are original work, rendered with the author's own tools.

## Source in this repository

- `src-pov721`: the current line (1.3.3) that this page describes, built for Path of Valheiman 7.x. Build it with `Build-PoVDivineOrb-pov721.ps1`.
- `src`: the earlier line (1.3.1).

## Download

Releases are on Hexium: https://valheim.hexium.gg/mods/Valheim_Senfdeckel/PoV_Divine_Orb

## Building

C# 5, compiled with `csc` from .NET Framework 4 by the `Build-*.ps1` script in this repository. The script expects a
local Valheim dedicated server with BepInEx (and Path of Valheiman where needed) in a `server` folder next to the
`Tools` folder this project came from; adjust the paths to build elsewhere. Offline tests, where present, are in `test/`.

## License

All rights reserved. The source is published for reading and reference; no permission is granted to copy, modify or
redistribute it. See `LICENSE`.
