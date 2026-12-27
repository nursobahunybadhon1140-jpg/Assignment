# CSC 2210 — OOP2 Lab 09 / Assignment 3 (ShopEase)

**Student Name:** Md. Nur Sobahani Badhon  
**Student ID:** 25-63192-3  
**Course:** CSC 2210 — Object Oriented Programming 2  
**Institution:** American International University–Bangladesh (AIUB)  
**Tech Stack:** C# (.NET Framework 4.8) Windows Forms, Microsoft SQL Server (`System.Data.SqlClient`)

## Overview
ShopEase is a role-based Windows Forms authentication and user management application developed for **Lab 09 (Part 03)** / **Assignment 3: Role Management, Sign Up/Sign In, and Security**. It supports three user roles (**Customer**, **Shop Owner**, and **Super Admin**), SHA-256 password hashing, login attempt lockout, and parameterized SQL Server queries.

## Project Structure (`Lab09_YourID/`)
- **`Program.cs`** — Application entry point launching `LoginForm`.
- **`Models/User.cs`** — Abstract `User` base class with polymorphic `CreateDashboard()` overridden by `Customer`, `ShopOwner`, and `SuperAdmin`.
- **`Data/UserRepository.cs`** — Parameterized ADO.NET (`SqlConnection`, `SqlParameter`) repository using the `"ShopEase"` connection string in `App.config`.
- **`Utils/PasswordHasher.cs`** — SHA-256 password hashing utility.
- **`Utils/Session.cs`** — Tracks the currently authenticated `User`.
- **`Forms/`** — `LoginForm` (3-failure login guard), `RegisterForm`, `CustomerForm`, `ShopOwnerForm`, and `SuperAdminForm`.
- **`Database/Setup.sql`** — SQL Server script that creates the `ShopEaseLab09` database (`dbo.Users` and `dbo.Shops`) and seed accounts.

## How to Run
1. Open **`Lab09_YourID/Database/Setup.sql`** in SQL Server Management Studio (SSMS) and execute it to create the `ShopEaseLab09` database.
2. Update the `ShopEase` connection string in **`Lab09_YourID/App.config`** if your SQL Server instance name differs.
3. Open **`Lab09_YourID/Lab09_YourID.sln`** in Visual Studio and press **F5** to build and run.
