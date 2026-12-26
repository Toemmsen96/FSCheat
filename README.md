# Fallout Shelter BepInEx Cheat

A comprehensive cheat mod for Fallout Shelter that adds an in-game menu with various quality-of-life improvements and cheats. This mod uses BepInEx as its modding framework and provides a user-friendly GUI interface for activating cheats.

## 🎮 What is This?

FSCheat is a BepInEx plugin for Fallout Shelter that gives you complete control over your vault through an easy-to-use in-game menu. Whether you want to speed up gameplay, experiment with different strategies, or just have fun, this mod provides the tools you need.

## ✨ Features

### Resource Management
- **Max Resources** - Toggle max out all vault resources (food, water, power)
- **Set Nuka-Cola Quantum** - Set your Quantum cola count
- **Set Nuka-Cola** - Set your regular Nuka-Cola count
- **Set Stimpacks & RadAway** - Adjust your medical supplies
- **Set Lunchboxes** - Get as many lunchboxes as you want
- **Set Pet Carriers** - Control your pet carrier count
- **Set Mr. Handy** - Add Mr. Handy robots to your vault
- **Set Pokerchips** - Add Pokerchips to your vault
- **Set Ultracite** - Add Ultracite to your vault
- **Override Storage Limit** - Override & Set Storage Limit
- **Override Item Limit** - Override & Set Item Limit 

### Dweller Management
- **Instant Baby** - Speed up pregnancy and childbirth
- **Instant Adult** - Instantly age up children to adults
- **Max Level Dwellers** - Level all dwellers to maximum level
- **Reset Dweller Levels** - Reset dweller levels back to 1
- **Set Max SPECIAL** - Max out all SPECIAL stats for dwellers
- **Finish All Training** - Complete all training room activities instantly
- **Create Random Dweller** - Generate new dwellers
- **Override Dweller limit** - Add more than 200 Dwellers
- **Set Max Happiness** - Make everyone Happy

### Items & Equipment
- **Overpowered Pets** - Make pets incredibly powerful
- ~~**Override Item Rarity** - Change the rarity of items~~ (_TBD/Was Planned_)
- **Override Weapon Damage** - Set the damage of all weapons (adjustable with a slider in the menu)
- **Full Scrap Return** _(toggle)_ - Get back the full crafting recipe (every junk component) when scrapping an item, instead of a random partial reward

### Crafting & Recipes
- **Unlock All Recipes** - Instantly unlock every crafting recipe
- **Free Crafting** _(toggle)_ - Bypass all crafting requirements — no ingredients or Nuka cost needed
- **Infinite Crafting Nuka** _(toggle)_ - Nuka cost is never deducted when crafting; ingredients still required
- **Bypass Crafting Level Requirement** _(toggle)_ - Access Rare and Legendary recipes regardless of crafting room upgrade level

### Rooms
- **Bypass Room Upgrade Requirement** _(toggle)_ - Remove the dweller count requirement to upgrade rooms (crafting rooms, Overseer, etc.)
- **Bypass Room Build Requirement** _(toggle)_ - Bypass the dweller count requirement to unlock building a room
- **No Rush Fail** _(toggle)_ - Rushing a room always succeeds, so it can never trigger an incident; the rush window's chance display is also updated to read "Impossible to fail"
- **Override & Set Incident Chance** _(toggle)_ - Set the chance of a random incident (fire, infestation, raiders, etc.) occurring to any percentage (slider in the menu or `/setincidentchance`); also updates the disaster chance shown on the Activate Rush window

### Events
- **Event Manager** - Trigger vault incidents on demand: raider, deathclaw and alien attacks (group size sliders), feral ghouls, fires, radroaches, mole rats, radscorpions and more (`/incident <type>`); room incidents hit the selected room or a random one. **Block Incident Type** opens a checkbox list to stop chosen incident types from happening on their own

### Utilities
- **Decrypt Game Saves** - Decrypt your save files for backup/editing
- **Encrypt Game Saves** - Re-encrypt save files after modifications

### Patches
- **Enable Premium Plus** - Enables Premium Plus Pass for free
- **Disable 200 Dweller limit** - Disables dweller limit for vault
- **Disable Living Quarters limit** - Disables Dweller limit for Living Quarters

## 📋 Requirements

- **Fallout Shelter** (Steam version)
- **BepInEx 5.x** - Modding framework for Unity games
- **CTDynamicModMenu** - Dependency for the in-game menu system (is included)
- **.NET Framework 4.8** - Required runtime (usually pre-installed on Windows)

## 🔧 Installation

1. **Download BepInEx**
   - Download BepInExInstaller from: https://github.com/Toemmsen96/BepInExInstallerGUI
   - Select the Windows or Linux Version

2. **Download Plugins.zip from NexusMods**
   - https://www.nexusmods.com/games/falloutshelter/mods/103/
   - Use the BepInExInstaller to select the zip and install the mods.

## 🎯 How to Use

1. **Launch the game** - The mod loads automatically when the game starts
2. **Open the cheat menu** - Press the configured hotkey (default can be found/changed in BepInEx config files)
3. **Select cheats** - Use the GUI menu to activate the cheats you want
4. **Customize hotkey** - Go to `BepInEx/config/` and edit the configuration file to change the menu hotkey
5. **Pick a theme** - The menu matches the game's own look; click Settings at the bottom of the menu to choose another theme

## 🛠️ Building from Source

### Prerequisites
- Visual Studio 2019 or later / .NET SDK
- .NET Framework 4.8 Developer Pack
- Game dependencies (Unity, BepInEx, etc.) placed in `Dependencies/` folder

### Build Steps
```bash
# Clone the repository
git clone https://github.com/Toemmsen96/FSCheat.git
cd FSCheat

# Copy Dependencies (look at deps.txt)
# Can be done using 
# https://github.com/Toemmsen96/BepInEx-Build-N-Copy/blob/main/copy_dependencies.sh or .ps1
../BepInEx-Build-N-Copy/copy_dependencies.sh .  
# BepInEx-Build-N-Copy is cloned aside from this Projects Dir here
# Or just find and copy them manually


# Build the project using normal dotnet 
dotnet build -c Release
# Output will be in bin/Release/net48/

# or use BepInEx-Build-N-Copy to copy them to the game automatically
../BepInEx-Build-N-Copy/build_n_copy.sh .  


```

### Dependencies Required
Place the following DLLs in the `Dependencies/` folder:
- `0Harmony.dll`
- `Assembly-CSharp.dll` (from Fallout Shelter)
- `BepInEx.dll`
- `BepInEx.Harmony.dll`
- `BepInEx.Preloader.dll`
- `CTDynamicModMenu.dll`
- `UnityEngine.dll`
- `UnityEngine.CoreModule.dll`


**Use at your own risk. Always backup your save files before using any mods.**

## 📝 License

This project is provided as-is for educational and personal use.

## 🤝 Contributing

Contributions, issues, and feature requests are welcome! Feel free to check the issues page or submit pull requests.

