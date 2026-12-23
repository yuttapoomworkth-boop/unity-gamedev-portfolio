# Unity GameDev Portfolio

Unity C# prototypes and hardened gameplay scripts for Game Developer internship applications, featuring a **2D Action-Platformer** and a **3D Hack-and-Slash / Action-Adventure (`Cyber blade`)**.

## Demo & Builds
- Gameplay Video (2D & 3D): `[ลิงก์ YouTube 2D GAME : https://youtu.be/rP4eBgTPL-I, ลิงก์ YouTube 3D GAME : https://youtu.be/8ktpaos-pbY]`
- Windows Build (.exe / .zip): `[ลิงก์ itch.io 2D GAME: https://yuttapoom.itch.io/splitblade, ลิงก์ itch.io 3D GAME: https://yuttapoom.itch.io/cyberblade]`, `[ไฟล์ .zip 2D GAME & 3D GAME: https://drive.google.com/drive/folders/1okOloVVq6dZ65RVZAMbfazg0VUVYR1-t?usp=drive_link]`

## Highlights
- **2D Action-Platformer**: Combat, multi-phase splitting Slime AI & Boss encounters, Drag-and-Drop + Stacking Inventory, NPC dialogue, Scene Flow, Win/Lose UI, and defensive programming audit (`null` checks, lifecycle guards, `OnDestroy` cleanup).
- **3D Hack-and-Slash (`Cyber blade`)**: Combo melee attacks, parry system, `Physics.OverlapBoxNonAlloc` hitbox flow, finisher sequences, enemy engagement/queue AI, camera/mouse controls, and settings.

## Repository Structure

```text
scripts/
├── 2d-action-platformer/
│   ├── Audio/
│   │   └── Audio.cs
│   ├── Boss/
│   │   ├── BossAnim.cs
│   │   ├── BossController.cs
│   │   ├── BossSkill.cs
│   │   └── BossStatus.cs
│   ├── EnemySys/
│   │   ├── EnemyAttack.cs
│   │   ├── EnemyHitColor.cs
│   │   └── EnemyTriggered.cs
│   ├── Features/
│   │   └── Potion/
│   │       └── Potion_Feature.cs
│   ├── Function/
│   │   ├── Count_Item.cs
│   │   ├── Drag.cs
│   │   ├── Drop_Item.cs
│   │   ├── Drop_Slot.cs
│   │   ├── IgnoreCollision.cs
│   │   ├── IgnorePlayerCollision.cs
│   │   ├── Inventory.cs
│   │   ├── InventoryManage.cs
│   │   ├── Pointer.cs
│   │   └── PushHit.cs
│   ├── Item/
│   │   ├── Collect_Item.cs
│   │   ├── ItemTrigger.cs
│   │   ├── Item_Drop.cs
│   │   └── Item_Stack.cs
│   ├── NPC/
│   │   └── NPC_TEXT.cs
│   ├── Player/
│   │   ├── PlayerAnim.cs
│   │   ├── PlayerAttack.cs
│   │   ├── PlayerController.cs
│   │   ├── PlayerStatus.cs
│   │   └── PlayerTriggered.cs
│   ├── Scenes_Manage/
│   │   └── SceneSwitcher.cs
│   ├── Slime/
│   │   ├── SlimeAnim.cs
│   │   ├── SlimeManage.cs
│   │   ├── SlimeMovement.cs
│   │   ├── SlimeSetActive.cs
│   │   └── SlimeStatus.cs
│   └── UI/
│       ├── EventUI.cs
│       ├── Setting.cs
│       └── Win.cs
└── 3d-cyber-blade/
    ├── Enemy/
    │   ├── Count_attacks.cs
    │   ├── EnemyAnim.cs
    │   ├── EnemyAttack.cs
    │   └── EnemyWanderAndQueueAI.cs
    ├── Function/
    │   ├── EnemyEngagementManager.cs
    │   ├── Finisher.cs
    │   └── Setting.cs
    ├── Player/
    │   ├── CooldownTimer.cs
    │   ├── MouseMoveMent.cs
    │   ├── Parry.cs
    │   ├── PlayerAnim.cs
    │   ├── PlayerAttack.cs
    │   ├── PlayerController.cs
    │   ├── PlayerState.cs
    │   └── SwordCollider.cs
    └── SceneManage/
        └── SceneManage.cs
