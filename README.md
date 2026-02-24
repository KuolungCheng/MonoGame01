# QGame

A sliding-block puzzle game built with **C# Windows Forms (.NET 8)**.

Developed by **Group 16 — Shouhua Lu & Kuolung Cheng**

---

## 📖 Overview

QGame is a puzzle game where players slide colored boxes into their matching colored doors to clear the board. The game includes a built-in **Level Designer** for creating and sharing custom levels.

---

## 🎮 Gameplay

### Goal
Move all colored boxes into their matching colored doors to complete each level.

### Grid Elements

| Element | Description |
|---------|-------------|
| **Wall** | Blocks box movement |
| **Red / Green / Blue Box** | Colored boxes the player moves |
| **Red / Green / Blue Door** | Target destination for each matching box |

### Controls

1. **Load** a level file from the Play panel
2. **Click** a colored box to select it (highlighted border appears)
3. Use the **arrow buttons** (↑ ↓ ← →) to slide the selected box
   - The box slides until it hits a **wall**, another **box**, or a **door**
   - If it reaches a **matching-color door** → the box disappears (success!)
   - If it hits a **wall**, **wrong-color door**, or another **box** → stops one cell before it
4. Clear all boxes to **complete the level** 🎉

### Screenshots

<img src="Group16_Lu_Cheng_QGame/Resources/screen-1.jpg" width="300" alt="Control Panel"/>
<img src="Group16_Lu_Cheng_QGame/Resources/screen-2.jpg" width="300" alt="Level Designer"/>
<img src="Group16_Lu_Cheng_QGame/Resources/screen-3.jpg" width="300" alt="Play"/>

### Stats Tracked
- **Boxes Remaining** — number of boxes yet to enter a door
- **Moves** — total number of arrow-button presses

---

## 🛠️ Level Designer

The built-in designer lets you create and save custom levels.

| Feature | Detail |
|---------|--------|
| Grid Size | 5×5 to 15×15 |
| Tools | None, Wall, Red/Green/Blue Door, Red/Green/Blue Box |
| Save / Load | Plain text (CSV-style) `.txt` file |

---

## 🚀 Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Windows OS (WinForms application)

### Build & Run
```bash
git clone https://github.com/KuolungCheng/MonoGame01.git
cd QGame
dotnet run --project Group16_Lu_Cheng_QGame
```
Or open `Group16_Lu_Cheng_QGame.sln` in **Visual Studio 2022** and press **F5**.

---

## 📄 License

This project is licensed under the [MIT License](LICENSE).
