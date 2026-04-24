
# 🎓 Automated Exam Routine Scheduler

![.NET Core](https://img.shields.io/badge/.NET%208.0-Purple?style=for-the-badge&logo=dotnet)
![MySQL](https://img.shields.io/badge/MySQL-Blue?style=for-the-badge&logo=mysql)
![Bootstrap](https://img.shields.io/badge/Bootstrap%205-563D7C?style=for-the-badge&logo=bootstrap)
![QuestPDF](https://img.shields.io/badge/QuestPDF-Red?style=for-the-badge)

A powerful, web-based platform built with **ASP.NET Core MVC** that completely automates the complex process of university exam scheduling. By utilizing an intelligent scheduling algorithm, this system generates 100% conflict-free routines in seconds, handling student overlaps, room capacities, and dynamic holidays.

**Created by:** Rahat Bin Hafiz

---

## ✨ Key Features

* **🧠 Intelligent Conflict Resolution:** Automatically ensures no student or teacher is double-booked across different courses or semesters.
* **📅 Smart Holiday Management:** Integrated with `Flatpickr` to allow easy multi-date selection to block out weekends and specific off-days.
* **🎓 Seniority Prioritization:** The algorithm schedules senior semesters first to guarantee core constraints are met early.
* **gap Enforcement:** Enforces a mandatory minimum 1-day study gap between exams for the same semester.
* **📄 One-Click PDF Export:** Generates beautiful, print-ready PDF routines instantly using the `QuestPDF` library.
* **🌓 Modern UI/UX:** Fully responsive design featuring a custom Dark/Light mode toggle, interactive dashboards, and loading states.
* **🏗️ Highly Relational Database:** Code-first Entity Framework architecture mapping complex relationships between Semesters, Courses, Teachers, Rooms, and Time Slots.

---

## 🛠️ Technology Stack

**Backend:**
* C# / ASP.NET Core 8.0 MVC
* Entity Framework Core (Code-First)
* Repository Pattern Architecture

**Database:**
* MySQL (`Pomelo.EntityFrameworkCore.MySql`)

**Frontend:**
* HTML5 / CSS3 (Custom CSS variables for theming)
* JavaScript / Bootstrap 5
* Flatpickr (Interactive multi-date calendars)

**PDF Generation:**
* QuestPDF

---

## 📸 Screenshots

*(Note: Replace these placeholder links with actual screenshots of your app!)*

| Dashboard Overview | Routine Generation Wizard |
| :---: | :---: |
| <img src="link-to-dashboard-image.png" width="400"/> | <img src="link-to-generation-image.png" width="400"/> |

| PDF Export Result | Dark Mode UI |
| :---: | :---: |
| <img src="link-to-pdf-image.png" width="400"/> | <img src="link-to-darkmode-image.png" width="400"/> |

---

## 🚀 Installation & Setup

Follow these steps to run the project locally on your machine.

### Prerequisites
* [.NET 8.0 SDK](https://dotnet.microsoft.com/download) installed.
* [MySQL Server](https://dev.mysql.com/downloads/mysql/) installed and running.
* Entity Framework Core tools installed globally (`dotnet tool install --global dotnet-ef`).

### Step-by-Step Instructions

**1. Clone the repository**
```bash
git clone [https://github.com/YourUsername/Exam-Routine-Scheduler.git](https://github.com/YourUsername/Exam-Routine-Scheduler.git)
cd Exam-Routine-Scheduler
