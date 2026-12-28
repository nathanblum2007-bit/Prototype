# Game Prototype
 
A 3D first-person survival game built in Unity (C#). Scavenge food, water, and ammo, and fight off enemies with guns and melee weapons, while hunger and thirst slowly work against you. Enemies chase you using A* pathfinding, and an AI companion fights at your side.
 
> **Status: work in progress.** See the [Roadmap](#roadmap) for what is finished and what is planned.
 
[Gameplay GIF]
 <img width="652" height="370" alt="demo" src="https://github.com/user-attachments/assets/1023371d-30a7-41c9-aea6-7c37f638817c" />

## Features
 
Implemented:
- First-person movement on a test arena
- Shooting and reloading, with bullets that detect collisions and deal damage
- Melee combat
- Zombie enemies that patrol, chase, and attack, using A* pathfinding
 
Planned:
- Hunger and thirst that drain over time, restored by food and water
- Pickups for food, water, ammo, and weapons
- A simple inventory with an equipped-weapon slot
- An AI companion that follows you and fights enemies
 
## Controls
 
| Key | Action |
|-----|--------|
| W A S D | Move |
| Mouse | Look |
| Left click | Shoot / attack |
| R | Reload |
| E | Pick up item |
| I | Open inventory |
 
## Technical highlights
 
- **A\* pathfinding:** grid-based A* with a binary heap for the open set. Based on [Sebastian Lague's A* series](https://www.youtube.com/@SebastianLague), then extended by me with [compatibility in 3d space, enemy states].
- **Enemy AI:** state machine with patrol, chase, and attack states.
 
## Getting started
 
**Run it**
1. Clone the repository:
   ```bash
   git clone https://github.com/nathanblum2007-bit/Prototype.git
   ```
2. Open Unity Hub, click **Add**, and select the cloned folder.
3. Open the scene at `Assets/Scenes/GameScene` and press **Play**.
 
## Roadmap
 
Built in this order. Each item is done when the described behaviour works in-game.
 
- [x] Test plane and player movement (move, look, jump)
- [x] Player shooting and reloading (hits deal damage to enemies)
- [x] Player melee attacking
- [x] Enemy A* pathfinding (enemies find and follow the player)
- [x] Zombie states (patrol, chase, attack)
- [ ] Player death and restart screen
- [ ] Player UI (ammo, health, hunger, thirst)
- [ ] Hunger and thirst (drain over time, restored by eating and drinking)
- [ ] Pickups (food, water, ammo, weapons)
- [ ] AI companion that follows the player
- [ ] AI companion states (follow, idle, attack)
- [ ] Inventory system
 
Possible later additions: temperature and coats, item weight affecting movement speed.
 
## Credits
 
- Pathfinding is based on Sebastian Lague's A* tutorial series.
- **[Guns Pack: Low Poly Guns Collection]** by [Fun Assets] ([link](https://assetstore.unity.com/packages/p/guns-pack-low-poly-guns-collection-192553)), licensed under [Standard Unity Asset Store EULA].
- **[Low Poly FPS Weapons Lite]** by [JustCreate] ([link](https://assetstore.unity.com/packages/3d/props/guns/low-poly-fps-weapons-lite-245929)), licensed under [Standard Unity Asset Store EULA].
- **[Simple low poly melee weapon pack]** by [Donthrukat] ([link](https://assetstore.unity.com/packages/3d/props/guns/simple-low-poly-melee-weapon-pack-396222)), licensed under [Standard Unity Asset Store EULA].


## Author
 
[Nathan Blum]
 
