# OtMegingjordSlotFix

A small fix for people who run **OtMegingjord** together with a mod that gives more than one utility slot, such as **ExtraSlots** (extra utility slots).

## The problem
OtMegingjord adds its upgrade bonus (level 2 and up) to your carry weight only when the game's single "utility item" field points at the belt. The game keeps one such field, even though you can wear several utility items with extra utility slots. If another utility item (for example the Wishbone) was equipped after the belt, the field points at that item instead, and OtMegingjord silently skips the upgrade bonus.

You still get the vanilla +150 from the belt, so nothing looks broken: a level 3 belt just gives you 175 less carry weight than its tooltip says. Equipping the items in the other order, or taking both off and putting them back on, "fixes" it until the next relog or death.

## What this mod does
It changes OtMegingjord's check so the belt counts when it is worn in **any** equipped slot, not only the game's single utility-item field. The equip order stops mattering. Nothing else is touched: no configuration, no items, no recipes.

## Install
- Client side only. The server does not need it. Install it on every player's game that uses OtMegingjord with extra utility slots.
- Requires OtMegingjord. Works without ExtraSlots too, but then there is nothing to fix.
- It patches OtMegingjord by reflection. If a future OtMegingjord version renames what it looks for, this mod writes a warning to the BepInEx log and does nothing, instead of breaking the game.
- Tested with OtMegingjord 1.0.0, ExtraSlots 1.2.24 and Valheim 1.0.30.

## How to check it works
Look for this line in `BepInEx/LogOutput.log`:

`OtMegingjord Slot Fix 1.0.0 loaded.`

Then equip your belt and a second utility item (for example the Wishbone) in both orders. Your carry weight should be the same either way.

## Credits
OtMegingjord is by OtMods. This mod contains none of its code; it only adds a patch at runtime.

## License
GPL-3.0. Source code is linked from this mod's website.
