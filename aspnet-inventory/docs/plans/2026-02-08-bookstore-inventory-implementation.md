# Bookstore Inventory Implementation Plan

> **For Claude:** REQUIRED SUB-SKILL: Use executing-plans (if available) or follow this plan task-by-task.

**Goal:** Transform the generic inventory system into a specialized bookstore management tool with reservation logic and multi-channel tracking.

**Architecture:** Extend the Clean Architecture domain entities, update CQRS handlers for availability logic, and add a custom distribution dashboard.

**Tech Stack:** .NET 9, EF Core (PostgreSQL/Supabase), MediatR, AutoMapper.

---

### Task 1: Extend Product Domain Model

**Files:**
- Modify: `/Users/jasonp/Documents/AI 研究中心/客戶專案/inventory/aspnet-inventory/Core/Domain/Entities/Product.cs`
- Modify: `/Users/jasonp/Documents/AI 研究中心/客戶專案/inventory/aspnet-inventory/Core/Application/Features/ProductManager/Queries/GetProductList.cs`

**Step 1: Add Fields to Entity**
Add `SafetyStock`, `IsOldEdition`, and `WholesalePrice` to `Product.cs`.

**Step 2: Update DTO and Mapping**
Update `GetProductListDto` and its mapping profile to include the new fields.

**Step 3: Commit**
```bash
git add Core/Domain/Entities/Product.cs Core/Application/Features/ProductManager/Queries/GetProductList.cs
git commit -m "feat: extend product entity with bookstore specific fields"
```

---

### Task 2: Database Migration

**Files:**
- Create: New EF Migration file.

**Step 1: Generate Migration**
Run: `export PATH="$PATH:/Users/jasonp/.dotnet/tools" && dotnet ef migrations add AddBookstoreFields -p Infrastructure/Infrastructure/Infrastructure.csproj -s Presentation/ASPNET/ASPNET.csproj --context DataContext`
Expected: PASS with "Done."

**Step 2: Apply Migration to Supabase**
Run: `export PATH="$PATH:/Users/jasonp/.dotnet/tools" && dotnet ef database update -p Infrastructure/Infrastructure/Infrastructure.csproj -s Presentation/ASPNET/ASPNET.csproj --context DataContext`
Expected: PASS with "Done."

**Step 3: Commit**
```bash
git add Infrastructure/Infrastructure/Migrations/
git commit -m "db: apply bookstore field migrations to Supabase"
```

---

### Task 3: Warehouse Initialization

**Files:**
- Modify: `/Users/jasonp/Documents/AI 研究中心/客戶專案/inventory/aspnet-inventory/Infrastructure/Infrastructure/SeedManager/SystemSeedManager.cs` (or similar)

**Step 1: Register New Warehouses**
Ensure `WH-MAIN` and `WH-RETURNS` are created by the system seeder.

---

### Task 4: Smart Availability Logic

**Files:**
- Modify: `/Users/jasonp/Documents/AI 研究中心/客戶專案/inventory/aspnet-inventory/Core/Application/Services/InventoryService.cs` (or equivalent calculation logic)

**Step 1: Implement Reservation Calculation**
Update the logic that calculates "Available Stock" to subtract:
1. `SafetyStock` (from Product table)
2. `Sum of Quantities` in `SalesOrders` where `Status == Draft`.

---

### Task 5: Distribution Dashboard

**Files:**
- Create: `Presentation/ASPNET/BackEnd/Controllers/DistributionController.cs`
- Create: `Presentation/ASPNET/Pages/Inventory/Distribution.cshtml`

**Step 1: Backend API**
Create an endpoint that returns a "Grid" of products and their channel-specific reservation counts.

**Step 2: Frontend View**
Build a table that mirrors the "種子村.xlsx" horizontal layout.

---

### Task 6: Data Import Script

**Files:**
- Create: `/Users/jasonp/Documents/AI 研究中心/客戶專案/inventory/aspnet-inventory/Scripts/ImportFromExcel.py`

**Step 1: Map Excel to Supabase**
Use the `pandas` logic we tested to map rows/columns to `Product` and `InventoryTransaction` tables.

**Step 2: Execute Import**
Run the script to populate the live Supabase database with your actual inventory.
