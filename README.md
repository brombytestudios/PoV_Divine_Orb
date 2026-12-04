# PoV Divine Orb

BepInEx plugin that adds three currency items to Path of Valheiman: the Divine Orb, the Mirror of Kalandra and the Corrupted Divine Orb.

## Features

- **Divine Orb**: adds a 7th, red enchant to a rare item that has all 6 properties (3 prefixes, 3 suffixes), is identified, not unique and not corrupted. Another orb rerolls it. Values come from a fixed list per item kind (weapon, armour, shield, jewellery) and scale with item level.
- **Mirror of Kalandra**: copies equipment (weapon, armour, shield, ring, belt, any rarity including uniques) with its PoV data, sockets, sigils, level and divine enchant into your inventory. The copy is marked Mirrored: no runes, no runic anvil, no enchanting, no Divine Orb, no further mirroring. Items with contents or data of other mods, such as backpack contents, cannot be mirrored.
- **Corrupted Divine Orb**: on a full rare item it multiplies one random property and corrupts the item with PoV's own corruption marker.
- Used like PoV's runes: PoV handles cursor, locks on corrupted items, consumption, message and tooltip refresh.
- Drops: PoV's currency drop, a chance from blue and gold enemies, and boss drops that follow PoV's unique gem bosses.
- Items mirrored by PoV 7's Tear of the Nameless are refused, and PoV 7's value recalculation on load is accounted for (since 1.3.1).
- Without the plugin, PoV ignores the stored keys and the items stay intact.

## Requirements

- Valheim with BepInEx.
- Path of Valheiman 6.0.16 (hard dependency); 1.3.1 also contains handling for PoV 7.

Unofficial add-on for Path of Valheiman by treextr, not affiliated with or endorsed by treextr. It ships no Path of Valheiman code or graphics and hooks into PoV at runtime.

## Installation

Put the DLL into `BepInEx/plugins/PoV_Divine_Orb/`.

Install on the server and on every player.

## Configuration

`BepInEx/config/senfdeckel.povdivineorb.cfg` (descriptions in the file are in German). Main settings:

| Section | Setting | Default | Meaning |
|---|---|---|---|
| Item | Stack size | 20 | Stack size of the Divine Orb |
| Drops | Currency weight | 8 | Weight in PoV's currency drop (0 = none) |
| Drops | Currency from level | 77 | Area level from which it can drop as currency |
| Drops | Blue enemy chance | 0.003 | Chance per blue enemy killed |
| Drops | Gold enemy chance | 0.01 | Chance per gold or rarer enemy killed |
| Drops | Boss drops like unique gems | true | Bosses drop it like their unique gems |
| Mirror | Boss chance factor | 0.1 | Share of the unique gem chance per boss kill |
| Mirror | Gold enemy chance | 0.0001 | Chance per gold or rarer enemy killed |
| Values | Scale below 77 / 77 to 129 / 130 and up | 0.6 / 0.8 / 1.0 | Enchant value scale by item level |
| Corrupted | Value factor | 2 | Factor for the random property |

Names, stack sizes and colours of all three items, and the Corrupted drop settings, are also configurable.

## Building

C# 5, compiled with `csc` from .NET Framework 4 via `Build-PoVDivineOrb.ps1`. The script expects a local Valheim dedicated server with BepInEx and PoV next to the Tools folder; adjust the paths to build elsewhere. Tests are in `test/`.

## License

All rights reserved. The source is published for reading and reference; no permission is granted to copy, modify or redistribute it.
