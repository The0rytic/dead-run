# 🧟 Dead Run

A top-down 2D zombie survival game built with Unity 6.0 LTS. Inspired by *Into the Dead* and *Vampire Survivors* — survive endless waves of zombies, collect upgrade cards, and spell out the secret word **E-S-C-A-P-E** to escape.

---

## 🎮 Gameplay

Survive 6 waves of zombies that grow increasingly dangerous. Each wave, a new letter from the word **ESCAPE** appears on the map as a rune. Collect the correct letter, wipe out all zombies, and advance to the next wave. Survive all 6 waves to win.

---

## 🕹️ Controls

| Input | Action |
|---|---|
| `WASD` / Arrow Keys | Move |
| `Space` | Dash |
| `Mouse` | Aim weapon |
| `Left Click` | Shoot |
| `Scroll Wheel` | Switch weapon |
| `1` | Rifle |
| `2` | Pistol |
| `3` | Shotgun |
| `4` | Bat (melee) |

---

## ⚔️ Weapons

| Weapon | Type |
|---|---|
| Rifle | Main weapon — hitscan, medium fire rate |
| Pistol | Secondary weapon — fast fire rate |
| Shotgun | Spread shot |
| Bat | Melee |

---

## 🧟 Zombie Types

| Type | Speed | Damage | Notes |
|---|---|---|---|
| Walker | Medium | Low | Most common in early waves |
| Runner | Fast | Low | Increases in mid waves |
| Bloater | Slow | High | Appears from wave 3+ |

Wave composition changes each wave — later waves have more Runners and Bloaters.

---

## 📈 Upgrade System

On level up, the game pauses and presents **3 random upgrade cards** to choose from. Upgrades modify player stats such as damage, fire rate, move speed, max health, and bullet pierce.

---

## 🔤 Word Puzzle

Each wave spawns runes on the map spelling out letters of **ESCAPE**. The player must step on the **correct letter** for that wave. Stepping on the wrong letter does nothing. Once the correct letter is collected and all zombies are dead, the next wave begins.

---

## 💾 Save System

The game saves automatically every **30 seconds** and can also be saved manually via the save button in the UI. Save data includes:

- Player position, health
- Ammo for all weapons
- Current wave and score
- Player level, XP, and all stats
- All zombie positions and health currently on the map

---

## 🛠️ Built With

- **Engine:** Unity 6.0 LTS
- **Language:** C#
- **Rendering:** 2D (Sprites, Tilemap)
- **Physics:** Rigidbody2D
- **Camera:** Cinemachine
- **UI:** TextMeshPro, Unity UI (Canvas)
- **Save Format:** JSON (via `JsonUtility`)

---

## 📁 Project Structure (Scripts)

```
Assets/Scripts/
├── Player/
│   ├── PlayerMovement.cs     # Movement, dash, auto-save, load game
│   ├── PlayerHealth.cs       # HP, damage, death
│   ├── PlayerStats.cs        # Level, XP, stats, buff system
│   └── PlayerShooter.cs      # Shooting input
│
├── Weapons/
│   ├── WeaponBase.cs         # Base class for all weapons
│   ├── WeaponPistol.cs
│   ├── WeaponRifle.cs
│   ├── WeaponShotgun.cs
│   ├── WeaponBat.cs
│   ├── WeaponManager.cs      # Weapon switching
│   └── WeaponHolder.cs       # Weapon aim (mouse direction)
│
├── Zombies/
│   ├── ZombieAI.cs           # Movement, obstacle avoidance, separation
│   ├── ZombieAttack.cs       # Attack logic
│   ├── ZombieHealth.cs       # HP, death
│   ├── ZombieData.cs         # Serializable data for save system
│   └── ZombieSpawner.cs      # Wave system, spawn logic
│
├── Upgrades/
│   ├── UpgradeData.cs        # ScriptableObject — upgrade definition
│   ├── UpgradeManager.cs     # Presents upgrade cards on level up
│   ├── UpgradeUI.cs          # UI panel
│   └── UpgradeCard.cs        # Individual card button
│
├── Save/
│   ├── SaveData.cs           # Serializable save data class
│   ├── SaveSystem.cs         # Read/write JSON to disk
│   └── SaveButtonUI.cs       # Manual save button
│
├── Puzzle/
│   ├── WordPuzzleManager.cs  # Tracks ESCAPE progress
│   ├── RuneSpawner.cs        # Spawns letter runes each wave
│   └── RuneSymbol.cs         # Individual rune — detects player touch
│
└── UI/
    ├── WaveAnnouncementUI.cs # Wave, death, win screen
    ├── AmmoUI.cs             # Ammo display
    ├── XpBarController.cs    # XP bar
    ├── SceneLoader.cs        # Scene transitions
    ├── Button.cs             # Main menu button
    ├── FlashLightController.cs
    ├── BulletBehaviour.cs
    └── BloodDrop.cs          # Blood particle on zombie death
```

---

## 🚀 How to Run

1. Clone the repository
2. Open with **Unity 6.0 LTS**
3. Open the `MainMenu` scene
4. Press **Play**

---

## 📝 Notes

- New Game starts fresh with Wave 1
- Continue Game loads from the last save file
- The game ends when the player dies (returns to Main Menu) or completes Wave 6 (Win Screen)