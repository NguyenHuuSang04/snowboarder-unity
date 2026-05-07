# Snow Boarder - 2D Physics-Based Racing Game

A high-speed 2D physics-based snowboarding game developed with **Unity 2021.3.45f1**. The project focuses on modular C# scripting, physics manipulation, and procedural environment design.

## 1. Technical Overview
- **Genre:** 2D Casual / Physics-based Platformer.
- **Engine:** Unity 2021.3.45f1.
- **Language:** C# (Advanced Physics Scripting).
- **Key Tools:**
    - **Sprite Shape:** For designing smooth, curved organic terrains.
    - **Particle System:** For immersive environment effects (snow, dust trails).
- **Architecture:** - **Modular Programming:** Separated logic into specialized components (`PlayerController.cs`, `CrashDetector.cs`, `FinishedLine.cs`) to ensure scalability and ease of debugging.
    - **Encapsulation:** Extensive use of `[SerializeField]` to protect data integrity while allowing fast iteration of physics parameters directly in the Unity Inspector.

## 2. Technical Implementation

### 2.1. Physics 2D & Mechanics Handling
- **Surface Effector 2D:** Utilized to create surface-based propulsion on snow terrain. The `speed` property is dynamically toggled in `PlayerController.cs` when the player activates the **Boost** key, providing a smooth acceleration feel.
- **Rigidbody 2D & Torque:** Implemented `AddTorque` within the `RotatePlayer()` method to handle mid-air rotations. This simulates realistic inertia and angular momentum for the snowboard.
- **Collision Detection Strategy:**
    - **OnTriggerEnter2D:** Applied in `FinishedLine.cs` and `CrashDetector.cs` to identify victory or failure zones without physically obstructing the player's movement.
    - **OnCollisionEnter2D/Exit2D:** Used in `DustTrail.cs` to toggle the particle emission based on ground contact, enhancing environmental realism.

### 2.2. Scripting Lifecycle & Logic Management
- **Component Caching:** Optimized performance by using `GetComponent<T>()` and `FindObjectOfType<T>()` within the `Start()` lifecycle method to cache references, avoiding expensive lookups during `Update()`.
- **Input Polling:** Captured user input (Left/Right/Up Arrows) within the `Update()` method to ensure zero-latency response for critical gameplay mechanics.
- **State Control:** Implemented a `canMove` boolean state to disable player controls immediately upon a crash, preventing logic errors after the game-over state is triggered.

### 2.3. Game Flow & Visual Effects
- **Scene Management:** Leveraged `SceneManager.LoadScene(0)` combined with `Invoke()` to create a timed delay (`magicNumber`) before resetting the level, allowing players to witness the crash or victory VFX/SFX.
- **VFX & SFX Integration:** Synchronized `ParticleSystem.Play()` and `AudioSource.PlayOneShot()` with gameplay events (landing, crashing, finishing) to enhance multisensory feedback.

## 3. Optimization & Source Control
- **Source Control (Git):** Followed professional **Git Flow** practices with clear, descriptive commit messages and organized Unity directory structures.
- **Resource Optimization:**
    - Utilized **Sprite Shape** instead of static sprites for long levels to reduce **Draw Calls** and optimize memory usage.
    - Organized assets into a clean directory structure: `Audio`, `Scenes`, `Scripts`, `Sprites`, and `Materials` for efficient project management.

---

## 4. How to Play
1. **Rotate:** Use the `Left` and `Right` arrow keys to rotate the board in the air.
2. **Boost:** Hold the `Up` arrow key to increase speed on the ground.
3. **Goal:** Reach the finish line without hitting your head on the ground!