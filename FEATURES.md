# FSCheat Features & Patches

This document lists all available features and patches in the FSCheat mod for Fallout Shelter.

## Table of Contents
- [Harmony Patches](#harmony-patches)
- [Cheat Commands](#cheat-commands)
  - [Dweller Cheats](#dweller-cheats)
  - [Resource Cheats](#resource-cheats)
  - [Weapon & Pet Cheats](#weapon--pet-cheats)
  - [Item Cheats](#item-cheats)
  - [Rooms](#rooms)
  - [Events](#events)
  - [Storage & Limit Overrides](#storage--limit-overrides)
  - [Save File Management](#save-file-management)

---

## Harmony Patches

These patches are automatically applied when the mod loads:

### Core Patches

- **Editor Mode Enabler**
  - Enables Unity Editor mode features
  - Always active

- **Instant Baby Birth**
  - Makes dwellers ready to give birth instantly
  - Toggleable via `/instababy` command
  - Patches: `Dweller.get_BabyReady`

- **Instant Child Growth**
  - Makes children grow to adults instantly
  - Toggleable via `/instaadult` command
  - Patches: `DwellerParameters.get_ChildhoodDuration`

### Population & Capacity Overrides

- **Maximum Dweller Count Override**
  - Removes dweller population limit (sets to 2,147,483,647)
  - Configuration: `Plugin.patchOverrideMaxDwellers`
  - Patches: `DwellerManager.get_MaximumDwellerCount`, `DwellerManager.get_VaultIsWithMaxPopulation`

- **Living Quarters Override**
  - Allows adding dwellers beyond living quarters capacity
  - Configuration: `Plugin.patchOverrideLivingQuarters`
  - Patches: `Vault.CanAddDwellers`

### Season Pass Features

- **Premium Plus Season Pass**
  - Automatically enables Premium Plus features
  - Configuration: `Plugin.overridePremiumPlusPass`
  - Patches: `BaseSeasonDataManager.ImportSaveData`

### Visual Enhancements

- **Card Color Customization**
  - Legendary Card Glow & Border: Magenta
  - Normal Card Glow & Border: Green
  - Rare Card Glow & Border: Cyan
  - Patches: `ItemParameters` (6 patches for glow and border colors)

### Tracking & Logging

- **Dweller Tracking**
  - Automatically tracks all dwellers, experiences, stats, and training slots
  - Used by cheat commands to manipulate dweller data
  - Patches: `Dweller.Awake`, `DwellerExperience` constructor, `DwellerStats` constructor, `TrainingSlot` constructor

- **Encryption Key Logging**
  - Logs encryption keys and vectors for save file manipulation
  - Patches: `StringCipher` methods, `PersistenceManager.Decrypt`

---

## Cheat Commands

### Dweller Cheats

#### `/maxdwel` - Max Level Dwellers
- **Description**: Levels all dwellers to maximum level (50)
- **Category**: Dwellers
- **Effect**: Gradually applies `LevelUP()` and max experience to all dwellers

#### `/maxspec` - Max Special Stats
- **Description**: Sets all dweller SPECIAL stats to 10
- **Category**: Dwellers
- **Effect**: Sets Strength, Perception, Endurance, Charisma, Intelligence, Agility, and Luck to maximum

#### `/fintrain` - Finish All Trainings
- **Description**: Instantly completes all ongoing dweller training
- **Category**: Dwellers
- **Effect**: Calls `FinishTraining()` on all training slots

#### `/resdwlvl` - Reset Dweller Levels
- **Description**: Resets all dwellers to level 1
- **Category**: Dwellers
- **Effect**: Sets level and experience to minimum values

#### `/genlegenddweller` - Create Random Legendary Dweller
- **Description**: Spawns a random legendary dweller at the vault entrance
- **Category**: Dwellers
- **Effect**: Creates a legendary dweller of random gender

#### `/instababy` - Instant Baby Cheat (Toggle)
- **Description**: Makes pregnant dwellers give birth instantly
- **Category**: Dwellers
- **Type**: Toggle
- **Effect**: Overrides pregnancy timer

#### `/instaadult` - Instant Adult Cheat (Toggle)
- **Description**: Makes children grow into adults instantly
- **Category**: Dwellers
- **Type**: Toggle
- **Effect**: Sets childhood duration to 0

---

### Resource Cheats

#### `/maxres` - Max Resources
- **Description**: Sets power, water, and food to maximum values
- **Category**: Resources
- **Effect**: Sets all three resources to 2,147,483,600

#### `/setres <amount>` - Set Resources
- **Description**: Sets power, water, and food to a specific value
- **Category**: Resources
- **Usage**: `/setres 1000`

#### `/nuka <amount>` - Set Nuka Cola
- **Description**: Sets Nuka Cola to specified amount
- **Category**: Resources
- **Usage**: `/nuka 9999`

#### `/quantum <amount>` - Set Nuka Quantum
- **Description**: Sets Nuka Cola Quantum to specified amount
- **Category**: Resources
- **Usage**: `/quantum 500`

#### `/pokerchip <amount>` - Set Poker Chips
- **Description**: Sets Poker Chip currency to specified amount
- **Category**: Resources
- **Usage**: `/pokerchip 10000`

#### `/setstimrad <amount>` - Set Stimpacks & Radaways
- **Description**: Sets both Stimpacks and Radaways to specified amount
- **Category**: Resources
- **Usage**: `/setstimrad 999`

#### `/setboxes <amount>` - Set Lunchboxes
- **Description**: Adds specified number of lunchboxes
- **Category**: Resources
- **Usage**: `/setboxes 50`
- **Note**: Omit amount to add just 1

#### `/setmrhandy <amount>` - Set Mr. Handy Boxes
- **Description**: Adds specified number of Mr. Handy boxes
- **Category**: Resources
- **Usage**: `/setmrhandy 10`
- **Note**: Omit amount to add just 1

#### `/setpetboxes <amount>` - Set Pet Carrier Boxes
- **Description**: Adds specified number of Pet Carrier boxes
- **Category**: Resources
- **Usage**: `/setpetboxes 20`
- **Note**: Omit amount to add just 1

---

### Weapon & Pet Cheats

#### `/overridedamage` - Override Weapon Damage (Toggle)
- **Description**: Sets the base damage of all weapons to the value of the **Damage** slider (1-1000, default 1000)
- **Category**: Weapons
- **Type**: Toggle + slider
- **Effect**: Prefixes weapon names with "OP" and overrides the damage dwellers deal in rooms, quests and the wasteland (damage bonuses from pets etc. still apply on top). The weapon definitions themselves are left untouched, so crafting keeps working
- **Patches**: `DwellerWeaponItem.get_RandomDamage`, `DwellerStats.get_DamageMin`/`get_DamageMax`, `DwellerWeaponItem.GetDamageAsString`, `DwellerWeaponItem.GetName`

#### `/overpoweredpets` - Overpowered Pets (Toggle)
- **Description**: Sets all pet bonus effects to 1000
- **Category**: Pets
- **Type**: Toggle
- **Effect**: Massively increases all pet bonuses
- **Patch**: `Pet.GetFollowerBonusForEffect`

---

### Item Cheats

#### `/fullscrapreturn` - Full Scrap Return (Toggle)
- **Description**: Returns the full crafting recipe (every junk component, full amounts) when scrapping an item, instead of a random partial reward
- **Category**: Items
- **Type**: Toggle
- **Effect**: Recomputes the scrap result from the item's crafting recipe rather than the game's randomized scrap tables
- **Patch**: `ScrappingParameters.ScrapItems`

---

### Rooms

#### `/norushfail` - No Rush Fail (Toggle)
- **Description**: Makes rushing a room always succeed, so an incident (fire, infestation, radroaches, etc.) can never be triggered
- **Category**: Rooms
- **Type**: Toggle
- **Effect**: Sets the game's own `ProductionRoom.CheatRushAlwaysSucceeds` flag; also overrides the chance shown on the Rush window to read "Impossible to fail" so the UI reflects the cheat
- **Patch**: `RushWindow.UpdateChance` (display only — the outcome itself is driven by the pre-existing `ProductionRoom.CheatRushAlwaysSucceeds` hook)

#### `/overrideincidentchance` - Override Incident Chance (Toggle)
- **Description**: Overrides the chance of a random incident (fire, infestation, raiders, etc.) occurring on its own, independent of rushing, *and* the disaster chance shown/used when rushing a room
- **Category**: Rooms
- **Type**: Toggle + slider
- **Usage**: Set the percentage with the **Chance %** slider (0-100) or `/setincidentchance <percent>`
- **Patches**: `VaultEmergencyState.GetEmergencyChance`, `ProductionRoom.GetRushData` (so the Activate Rush window reflects the same overridden percentage)

#### `/setincidentchance <percent>` - Set Incident Chance
- **Description**: Sets the random incident chance to a specific percentage (0-100), same value as the Chance % slider; requires `/overrideincidentchance` active
- **Category**: Rooms
- **Usage**: `/setincidentchance 0` (never), `/setincidentchance 100` (always)
- **Note**: Must be used with Override Incident Chance enabled

---

### Events

Start vault incidents on demand. Every command queues the incident the same way the game queues a random one, so it starts as soon as the vault is idle (entrance door closed, no dialog open, not in build or assign mode). Nothing happens while another incident is running, a room is being rushed, or another incident is already queued; the commands tell you why. Requires a loaded vault with the tutorial finished.

Invaders (raiders, deathclaws, feral ghouls, aliens, ...) arrive at the vault door and fight their way down. Room incidents (fire, radroaches, mole rats, radscorpions) start in the **selected room** (the room you are zoomed in on or have highlighted) and otherwise in a random room. Rooms being built, burned, recovering or already in an incident are skipped, as are elevators.

#### `/raiders` - Raider Attack
- **Description**: Sends a raider group to attack the vault door
- **Category**: Events
- **Slider**: **Raiders** (0-25, default 0 = game default, which grows with the vault level). Each raider keeps the game's per-raider health, so a bigger group is proportionally tougher
- **Patch**: `RaidersMgr.PrepareBeginAttackInvaders` (prefix, only active while this command starts the attack and the slider is above 0)

#### `/deathclaws` - Deathclaw Attack
- **Description**: Sends deathclaws to break through the vault door
- **Category**: Events
- **Slider**: **Deathclaws** (1-15, default 3 = game default)
- **Effect**: Temporarily sets `DeathclawMgr.m_deathclawInitialCount` for this attack only

#### `/ghouls` - Feral Ghoul Attack
- **Description**: Sends feral ghouls to attack the vault door (game-default group size)
- **Category**: Events

#### `/aliens` - Alien Attack
- **Description**: Sends aliens to attack the vault door
- **Category**: Events
- **Slider**: **Aliens** (0-25, default 0 = game default, which grows with the vault level). Works like the Raiders slider
- **Patch**: `RaidersMgr.PrepareBeginAttackInvaders` (same prefix as `/raiders`)

#### `/fire` - Start Fire
- **Description**: Starts a fire in the selected room, otherwise in a random room
- **Category**: Events
- **Usage**: `/fire` or `/fire random` (always a random room)

#### `/radroaches` - Radroach Infestation
- **Description**: Starts a radroach infestation in the selected room, otherwise in a random room
- **Category**: Events
- **Usage**: `/radroaches` or `/radroaches random`

#### `/molerats` - Mole Rat Infestation
- **Description**: Starts a mole rat infestation in the selected room, otherwise in a random room at the edge of the vault (where the game lets mole rats dig in)
- **Category**: Events
- **Usage**: `/molerats` or `/molerats random`

#### `/radscorpions` - Radscorpion Attack
- **Description**: Starts a radscorpion attack in the selected room, otherwise in a random room
- **Category**: Events
- **Usage**: `/radscorpions` or `/radscorpions random`

#### `/incident <type> [random]` - Trigger Incident
- **Description**: Starts any incident type by name
- **Category**: Events
- **Types**: `raiders`, `deathclaws`, `ghouls`, `fire`, `radroaches`, `molerats`, `radscorpions`, `protectrons`, `aliens`, `securitrons`, `enclavesecurity`, `enclavepowerarmor`, `gen1synth`, `gen2synth`
- **Usage**: `/incident fire`, `/incident molerats random`, `/incident aliens`
- **Note**: Raider, deathclaw and alien group sizes come from the sliders above. Securitrons, Enclave and synth incidents only work in season vaults (the game's own rule), and types blocked by the active season are refused

#### `/blockincident` - Block Incident Type (Checkboxes)
- **Description**: Click it in the menu to open a list of all incident types and check the ones that should never happen on their own (random incidents, and deathclaws drawn in by the radio or an open vault door). **All** / **None** check or clear everything. Blocked types are left out of the random pick, so the remaining types still happen at the normal rate
- **Category**: Events
- **Usage**: Checkboxes in the menu, or typed: `/blockincident deathclaws` (toggle), `/blockincident all`, `/blockincident none`, `/blockincident list`
- **Persistence**: Every checkbox is saved in the CTDynamicModMenu config; a block list from an older version is taken over
- **Note**: Incidents from failed rushes are not affected (use `/norushfail`), and the Events commands above still work for blocked types
- **Patch**: `VaultEmergencyState.IsAllowed` (postfix)

---

### Storage & Limit Overrides

#### `/overridestoragelimit` - Override Storage Limit (Toggle)
- **Description**: Removes storage limits for resources and items
- **Category**: Resources
- **Type**: Toggle
- **Default**: Enabled
- **Effect**: Sets max storage to 1,073,741,823
- **Patches**: `Inventory.SetMaxItems`, `VaultStorage.AddModifier`

#### `/setstoragelimit <amount>` - Set Storage Limit
- **Description**: Sets custom storage limit (requires `/overridestoragelimit` active)
- **Category**: Resources
- **Usage**: `/setstoragelimit 500000`
- **Note**: Must be used with Override Storage Limit enabled

#### `/overridepetlimit` - Override Pet Limit (Toggle)
- **Description**: Removes pet storage limits
- **Category**: Resources
- **Type**: Toggle
- **Default**: Enabled
- **Effect**: Sets max pet storage to maximum values
- **Patches**: `Inventory.SetMaxItems`, `VaultStorage.AddModifier`
- **Note**: Currently commented out in active cheats list

---

### Save File Management

#### `/decryptsaves [file_path]` - Decrypt Game Saves
- **Description**: Decrypts Fallout Shelter save files to JSON format
- **Category**: Saves
- **Usage**: `/decryptsaves` or `/decryptsaves C:\Custom\Path\output`
- **Default Location**: `%LocalAppData%\FalloutShelter\decrypted_Vault{n}.json`
- **Effect**: 
  - Finds all `.sav` files in save directory
  - Decrypts using game's cipher
  - Pretty-prints JSON output
  - Creates numbered files for each save

#### `/encryptsaves [file_path]` - Encrypt Game Saves
- **Description**: Re-encrypts modified JSON files back to `.sav` format
- **Category**: Saves
- **Usage**: `/encryptsaves` or `/encryptsaves C:\Custom\Path\input`
- **Default Location**: Reads from `%LocalAppData%\FalloutShelter\decrypted_Vault{n}.json`
- **Effect**:
  - Reads decrypted JSON files
  - Minifies JSON
  - Encrypts using game's cipher
  - Creates backup of original saves
  - Writes encrypted data back to `.sav` files

---

### Recipes (Currently Disabled)

#### `/unlockallrecipes` - Unlock All Recipes
- **Description**: Unlocks all crafting recipes in the game
- **Category**: Recipes
- **Status**: ⚠️ Commented out in active cheats list
- **Effect**: Calls `Items.UnlockAllRecipes()`

---

## Configuration Options

The following boolean flags can be configured in the Plugin class:

- `instaBabyCheatEnabled` - Controls instant baby birth
- `instaAdultCheatEnabled` - Controls instant child growth
- `overrideWeaponDamageEnabled` - Controls weapon damage override
- `overridePremiumPlusPass` - Controls season pass override
- `patchOverrideMaxDwellers` - Controls max dweller limit removal
- `patchOverrideLivingQuarters` - Controls living quarters limit override

---

## Technical Notes

### Tracking Systems

The mod maintains several lists to track game objects:
- `dwellers` - All Dweller instances
- `dwellerExperiences` - All DwellerExperience instances
- `dwellerStats` - All DwellerStats instances
- `trainingSlots` - All TrainingSlot instances
- `dwellerChildren` - All DwellerChild instances

### Encryption Details

The mod captures encryption keys and initialization vectors used by the game:
- `keyBytes` - AES encryption key
- `ivBytes` - AES initialization vector
- `decryptPassphrase` - String passphrase used for encryption

These are logged and used for save file manipulation.

---

## Version Information

- **Mod GUID**: `toemmsen.FSCheats`
- **Mod Name**: FSCheats
- **Mod Version**: 1.0.0
- **Dependencies**: 
  - BepInEx
  - Toemmsen96.CTDynamicModMenu
  - HarmonyLib

---

*Last Updated: February 26, 2026*
