# Unity GameDev Portfolio

Unity C# prototypes and hardened gameplay scripts for Game Developer internship applications, featuring a **2D Action-Platformer** and a **3D Hack-and-Slash / Action-Adventure (`Cyber blade`)**.

## Demo & Builds
- Gameplay Video (2D & 3D): `[ใส่ลิงก์ YouTube / Google Drive]`
- Windows Build (.exe / .zip): `[ใส่ลิงก์ itch.io / Google Drive]`

## Repository Structure

```text
scripts
    ├───2d-action-platformer
    │   ├───Audio
    │   │       Audio.cs
    │   │       Audio.cs.meta
    │   │
    │   ├───Boss
    │   │       BossAnim.cs
    │   │       BossAnim.cs.meta
    │   │       BossController.cs
    │   │       BossController.cs.meta
    │   │       BossSkill.cs
    │   │       BossSkill.cs.meta
    │   │       BossStatus.cs
    │   │       BossStatus.cs.meta
    │   │
    │   ├───EnemySys
    │   │       EnemyAttack.cs
    │   │       EnemyAttack.cs.meta
    │   │       EnemyHitColor.cs
    │   │       EnemyHitColor.cs.meta
    │   │       EnemyTriggered.cs
    │   │       EnemyTriggered.cs.meta
    │   │
    │   ├───Features
    │   │   │   Potion.meta
    │   │   │
    │   │   └───Potion
    │   │           Potion_Feature.cs
    │   │           Potion_Feature.cs.meta
    │   │
    │   ├───Function
    │   │       Count_Item.cs
    │   │       Count_Item.cs.meta
    │   │       Drag.cs
    │   │       Drag.cs.meta
    │   │       Drop_Item.cs
    │   │       Drop_Item.cs.meta
    │   │       Drop_Slot.cs
    │   │       Drop_Slot.cs.meta
    │   │       IgnoreCollision.cs
    │   │       IgnoreCollision.cs.meta
    │   │       IgnorePlayerCollision.cs
    │   │       IgnorePlayerCollision.cs.meta
    │   │       Inventory.cs
    │   │       Inventory.cs.meta
    │   │       InventoryManage.cs
    │   │       InventoryManage.cs.meta
    │   │       Pointer.cs
    │   │       Pointer.cs.meta
    │   │       PushHit.cs
    │   │       PushHit.cs.meta
    │   │
    │   ├───Item
    │   │       Collect_Item.cs
    │   │       Collect_Item.cs.meta
    │   │       ItemTrigger.cs
    │   │       ItemTrigger.cs.meta
    │   │       Item_Drop.cs
    │   │       Item_Drop.cs.meta
    │   │       Item_Stack.cs
    │   │       Item_Stack.cs.meta
    │   │
    │   ├───NPC
    │   │       NPC_TEXT.cs
    │   │       NPC_TEXT.cs.meta
    │   │
    │   ├───Player
    │   │       PlayerAnim.cs
    │   │       PlayerAnim.cs.meta
    │   │       PlayerAttack.cs
    │   │       PlayerAttack.cs.meta
    │   │       PlayerController.cs
    │   │       PlayerController.cs.meta
    │   │       PlayerStatus.cs
    │   │       PlayerStatus.cs.meta
    │   │       PlayerTriggered.cs
    │   │       PlayerTriggered.cs.meta
    │   │
    │   ├───Scenes_Manage
    │   │       SceneSwitcher.cs
    │   │       SceneSwitcher.cs.meta
    │   │
    │   ├───Slime
    │   │       SlimeAnim.cs
    │   │       SlimeAnim.cs.meta
    │   │       SlimeManage.cs
    │   │       SlimeManage.cs.meta
    │   │       SlimeMovement.cs
    │   │       SlimeMovement.cs.meta
    │   │       SlimeSetActive.cs
    │   │       SlimeSetActive.cs.meta
    │   │       SlimeStatus.cs
    │   │       SlimeStatus.cs.meta
    │   │
    │   └───UI
    │           EventUI.cs
    │           EventUI.cs.meta
    │           Setting.cs
    │           Setting.cs.meta
    │           Win.cs
    │           Win.cs.meta
    │
    └───3d-cyber-blade
        ├───Enemy
        │       Count_attacks.cs
        │       Count_attacks.cs.meta
        │       EnemyAnim.cs
        │       EnemyAnim.cs.meta
        │       EnemyAttack.cs
        │       EnemyAttack.cs.meta
        │       EnemyWanderAndQueueAI.cs
        │       EnemyWanderAndQueueAI.cs.meta
        │
        ├───Function
        │       EnemyEngagementManager.cs
        │       EnemyEngagementManager.cs.meta
        │       Finisher.cs
        │       Finisher.cs.meta
        │       Setting.cs
        │       Setting.cs.meta
        │
        ├───Player
        │       CooldownTimer.cs
        │       CooldownTimer.cs.meta
        │       MouseMoveMent.cs
        │       MouseMoveMent.cs.meta
        │       Parry.cs
        │       Parry.cs.meta
        │       PlayerAnim.cs
        │       PlayerAnim.cs.meta
        │       PlayerAttack.cs
        │       PlayerAttack.cs.meta
        │       PlayerController.cs
        │       PlayerController.cs.meta
        │       PlayerState.cs
        │       PlayerState.cs.meta
        │       SwordCollider.cs
        │       SwordCollider.cs.meta
        │
        └───SceneManage
                SceneManage.cs
                SceneManage.cs.meta
