# 🍕 Pizza Order — C# Windows Forms
<p align="center">
  <img src="assets/preview.png" alt="Pizza Order Dark Mode Preview" width="750"/>
</p>

A desktop pizza ordering application built with **C#** and **Windows Forms**, featuring a custom **Dark Mode** UI and real-time order summary and price calculation.

---

## ✨ Features
- 📏 **Full Customization:** Choose pizza size (`Small` / `Medium` / `Large`), crust type, toppings, and dining option (`Eat In` / `Take Out`).
- ⚡ **Live Updates (Single Source of Truth):** Centralized `UpdateOrderSummary()` method keeps the summary and total price in sync without duplicating logic.
- ✅ **Order Confirmation & Reset:** Confirmation dialog locks the form after placing an order, with a one-click `Reset Form` button to start fresh.
- 🌙 **Custom Dark Mode:** Clean dark palette (`24, 24, 27` background with amber accents) for better visual clarity.

---

## 🛠️ Tech Stack
- **C#** (.NET / Windows Forms)
- **Visual Studio**

---

## 🧠 What I Learned & Refactored
- Refactored scattered event-based calculations into a single `UpdateOrderSummary()` method for cleaner, more maintainable code.
- Removed unused designer event handlers (`_Click`, `_Enter`) and configured `.gitignore` to keep the repository clean before pushing to GitHub.

---

<p align="center">
  Made with patience by <b>Dev</b> 🖤☕
</p>
