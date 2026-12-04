# ABI.change

**Every step you take grows the world back.**

ABI.change is a cozy, gamified walking adventure for adults 40+. Your real-world steps power ABI, a small explorer, on a journey to bring a sleeping world back to life: repairing viaducts, restarting wind turbines and making greenhouses bloom again, one step at a time.

Built with Unity.

---

## Why

Europe is slowly sitting down. Around 150 million Europeans never exercise, and sedentary work brings back pain, sick days and lower wellbeing.

ABI.change is designed to be offered through **corporate welfare programmes**: *employers pay, workers play.* Companies get a simple wellbeing tool for their teams, and employees get a reason to go for a walk every day.

## How it works

The core loop is **Walk → Earn → Explore**:

1. **Walk**: the app reads your daily steps from your phone. Every step counts, even a short activity helps.
2. **Earn**: reaching daily goals unlocks coins, points, items (Compass, Strider Boots, Ancient Seed…) and achievements.
3. **Explore**: spend your steps and stamina to guide ABI through his world, find collectibles, meet characters and restore places.

### Features

- **Continuous exploration game**: a persistent 3D world that grows as you walk
- **Step-based rewards**: daily goals, streaks, coins and items
- **Personalised exploration**: choose where to go next on the world map
- **Evolving virtual world**: restored places stay restored and free to explore again
- **Persistent companion**: ABI waits for you and reminds you when it's time for a walk
- **Companion app and widgets**: today's steps, weekly progress, backpack, map and home-screen widgets

### Regions

| Region | Description |
|---|---|
| **Overgrown Station** | Help ABI bring the old station back to life, one island at a time |
| **Valley of Falls** | Deep in the desert, the water has returned. Explore the canyon and its oases |
| **Blossom Shrine** | Climb to the shrine among the cherry blossoms |
| **Frostlight Village** | Under the northern lights, glowing windows guide you to the lighthouse |
| **The Sunken Line** | *Coming soon* |

---

## Getting started

### Requirements

- **Unity**: use the version listed in `ProjectSettings/ProjectVersion.txt` (Unity Hub will suggest it automatically)
- **Git** and **[Git LFS](https://git-lfs.com/)**: 3D models, textures and other large assets are stored with LFS

### Clone the project

```bash
git lfs install
git clone https://github.com/llevtizia/abi-change.git
cd abi-change
git lfs pull
```

Then open the folder from **Unity Hub -> Add -> Add project from disk**. The first import can take a few minutes.

> **Note:** if you clone without Git LFS installed, models and textures will be small text "pointer" files and won't load in Unity. Install LFS and run `git lfs pull`.

### Project structure

```
Assets/
├── Art/            # Models, materials and environments (Intro, Platform, Racing, Shooter…)
├── Data/           # ScriptableObject data (e.g. coins)
├── Scenes/         # Game scenes, including Intro and level templates
├── Scripts/        # Game code (Intro sequence, editor tools…)
├── ThirdParty/     # External packages (Feel)
└── mascotte/       # ABI character textures
```

---

## Contributing

We work directly on this repository. Please:

1. Pull before you start working: `git pull origin main`
2. Close Unity before switching branches or pulling big changes
3. Create a branch for bigger features: `git checkout -b feature/my-feature`
4. Commit `.meta` files together with their assets: Unity needs them
5. Push and open a Pull Request, or merge into `main` only once it's tested

---

## Pilot programme

We're looking for **companies willing to test ABI.change**.

- **You give:** a group of 30–100 volunteers for 8 weeks
- **You get:** free access, a wellbeing report and early-partner terms

*Walk with us. Become a pilot partner.*

---

## Tell us what you think

Tried ABI.change? We'd love to hear about your experience. Scan the QR code or [open the questionnaire](https://docs.google.com/forms/d/1UqK4YAGwqEk_lvfI20crsjEmJhADwi3y4mP2GOpi_XM/viewform) to fill in our short evaluation form:

<p align="center">
  <a href="https://docs.google.com/forms/d/1UqK4YAGwqEk_lvfI20crsjEmJhADwi3y4mP2GOpi_XM/viewform">
    <img src="feedback-qr.png" alt="QR code to the ABI.change evaluation questionnaire" width="220">
  </a>
</p>

Your feedback helps us make every walk better.

---

## Team

*Game makers, storytellers, behaviour experts.*

| Name | Role |
|---|---|
| Enrico | Developer |
| Letizia | Developer |
| Uygar | Marketing & Research |
| Fahmida | Team Coordinator |
| Maria | Psychology Expert |

---

## Credits

- 3D assets by [Kenney](https://kenney.nl) (CC0)
- [Feel](https://feel.moremountains.com/) by More Mountains
- ABI.change concept: [ibechange.eu](https://ibechange.eu)

*See you on the trail.* 