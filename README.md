# 🏝️ NoIdeaGame

A chaotic multiplayer co-op zombie survival prototype built in **Unity**. Fight off waves of zombies on a procedurally generated island, throw random objects, and survive with friends.

![Unity](https://img.shields.io/badge/Unity-6-000000?style=flat&logo=unity)
![Networking](https://img.shields.io/badge/Networking-FishNet-blue?style=flat)
![Language](https://img.shields.io/badge/Language-C%23-239120?style=flat&logo=csharp)

---

## ✨ Features

* **Character Controller** Customized character controller built from scratch, without the use of the RigidBody component.
* **Client-Authoritative Multiplayer:** Seamless co-op networking powered by FishNet, designed for responsive player movement and snappy combat.
* **Procedural Island Generator:** Generates a complete, playable island terrain every run with natural elevation and coastlines.
* **Custom Shaders & Visuals:** Stylized low-poly aesthetic featuring custom shaders for dynamic water and skybox rendering.
* **Combat & Physics System:**
  * Gunplay with raycast shooting and impact feedback.
  * Object throwing mechanics.
  * Wave-based zombie enemies with hit detection and ragdoll/elimination physics.

---

## 🛠️ Tech Stack

* **Engine:** Unity 6
* **Networking:** FishNet
* **Language:** C#
* **Shaders:** Unity Shader Graph / HLSL

---

## 🚀 Getting Started

### Prerequisites
* Unity 6
* Git

### Installation
1. Clone the repository:
   ```bash
   git clone [https://github.com/antospano/NoIdeaGame.git](https://github.com/antospano/NoIdeaGame.git)
   ```
2. Open the project folder in **Unity Hub**.
3. Load the main scene and press **Play** (or build and run multiple instances to test multiplayer).

---

## 🎮 Controls

| Action | Key / Input |
| :--- | :--- |
| **Move** | `W` `A` `S` `D` |
| **Jump** | `Space` |
| **Shoot** | `Left Click` |
| **Throw Object** | `Left Click` |

---

## 👤 Author

**Antonio Spanò** ([@antodevv](https://www.youtube.com/@antodevv))
* Portfolio: [antoniospano.dev](https://antoniospano.dev)
* GitHub: [@antospano](https://github.com/antospano)
