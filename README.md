# ShopEase — Role-Based Login & Session Management (OOP2 Lab 09)

**Student Name:** Md. Nur Sobahani Badhon  
**Student ID:** `25-63192-3`  
**Course:** CSC 2210 — Object Oriented Programming 2 (Fall 2026–2027)  
**Institution:** American International University–Bangladesh (AIUB)  
**Tech Stack:** C# (.NET Framework 4.8), Windows Forms, Microsoft SQL Server (ADO.NET)

## Overview
**ShopEase** is a role-based authentication, registration, and session management Windows Forms application built for **CSC 2210 OOP2 Lab 09 (Part 03)** (*Role Management, Sign Up/Sign In, and Security*). It routes three roles—**Super Admin**, **Shop Owner**, and **Customer**—to dedicated dashboards using OOP abstraction, inheritance, and polymorphism, backed by a normalized SQL Server database (`ShopEaseLab09`) with parameterized ADO.NET queries and SHA-256 password hashing.

## Key Features
- **Role-Based Login (`Forms/LoginForm.cs`):** Authenticates against `ShopEaseLab09` using parameterized SQL queries, enforces a 3-attempt lockout, and blocks `Pending` or `Suspended` accounts.
- **Polymorphic User Hierarchy (`Models/User.cs`):** Abstract `User` base class with `SuperAdmin`, `ShopOwner`, and `Customer` subclasses overriding `CreateDashboard()`.
- **Session Management (`Utils/Session.cs`):** Tracks `Session.CurrentUser` across active forms and clears session state on logout.
- **Validated Registration (`Forms/RegisterForm.cs`):** Supports Customer and Shop Owner sign-up with validation and duplicate checks, storing shop details in `dbo.Shops` for Shop Owners.
- **Super Admin & Role Dashboards (`Forms/SuperAdminForm.cs`, `ShopOwnerForm.cs`, `CustomerForm.cs`):** Dedicated dashboards per role, with role/status filtering and account management in `SuperAdminForm`.

## Database Schema (`Lab09_YourID/Database/Setup.sql` — `ShopEaseLab09`)
- **`dbo.Users`:** `UserId` (PK, IDENTITY), `FullName`, `Username` (UQ), `PasswordHash` (SHA-256), `Email` (UQ), `Phone`, `Role` (`SuperAdmin`, `ShopOwner`, `Customer`), `Status` (`Active`, `Pending`, `Suspended`), `CreatedAt`.
- **`dbo.Shops`:** `ShopId` (PK, IDENTITY), `OwnerId` (FK → `dbo.Users.UserId`, UQ — 1:0..1 relationship), `ShopName`, `Location`.

## Seed Test Accounts (Password for all: `1234`)
| Role | Full Name | Username | Email | Status | Shop |
| :--- | :--- | :--- | :--- | :--- | :--- |
| SuperAdmin | Platform Owner | `admin` | `admin@shopease.com` | Active | — |
| ShopOwner | Karim Uddin | `karim` | `karim@techzone.com` | Active | TechZone (Dhaka) |
| ShopOwner | Nasrin Akter | `nasrin` | `nasrin@bookhouse.com` | Active | BookHouse (Chattogram) |
| ShopOwner | Tanvir Hasan | `tanvir` | `tanvir@fashionbd.com` | Pending | Fashion BD (Dhaka) |
| Customer | Rafi Ahmed | `rafi` | `rafi@gmail.com` | Active | — |
| Customer | Sadia Islam | `sadia` | `sadia@gmail.com` | Suspended | — |

## Project Structure (`Lab09_YourID/`)
- `Program.cs` — Application entry point launching `LoginForm`
- `App.config` — SQL Server connection string (`ShopEase`)
- `Database/Setup.sql` — Complete DDL and seed script for `ShopEaseLab09`
- `Data/UserRepository.cs` — Parameterized ADO.NET data access repository
- `Models/User.cs` — Abstract `User` class and `SuperAdmin`, `ShopOwner`, `Customer` subclasses
- `Utils/PasswordHasher.cs` & `Utils/Session.cs` — SHA-2
