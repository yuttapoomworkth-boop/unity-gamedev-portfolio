# Unity GameDev Portfolio

Unity C# prototypes and hardened gameplay scripts for Game Developer internship applications, featuring a **2D Action-Platformer** and a **3D Hack-and-Slash / Action-Adventure (`Cyber blade`)**.

## Demo & Builds
- Gameplay Video (2D & 3D): `[ใส่ลิงก์ YouTube / Google Drive]`
- Windows Build (.exe / .zip): `[ใส่ลิงก์ itch.io / Google Drive]`

## Repository Structure

```text
scripts/
├── 2d-action-platformer/
│   ├── Audio/           # Audio handling
│   ├── Boss/            # Boss AI, status, skills, animations
│   ├── EnemySys/        # Enemy detection, hit feedback, attack
│   ├── Features/        # Potion & gameplay features
│   ├── Function/        # Inventory, drag/drop, item stacking, collision helpers
│   ├── Item/            # Item collection, drops, triggers
│   ├── NPC/             # Dialogue system
│   ├── Player/          # Movement, combat, animation, status, triggers
│   ├── Scenes_Manage/   # Scene transitions
│   ├── Slime/           # Multi-phase splitting slime AI & management
│   └── UI/              # Win/Lose flow, settings, event UI
└── 3d-cyber-blade/
    ├── Enemy/           # Enemy AI, attack queue, animations
    ├── Function/        # Engagement manager, finisher, settings
    ├── Player/          # Controller, state, combo attack, parry, hitbox, camera/mouse
    └── SceneManage/     # Scene flow
