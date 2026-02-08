# Bookstore Inventory System Redesign

## Overview
Adaptation of the existing ASP.NET Core Inventory System to support specialized bookstore operations, including safety stock (安庫量), multi-channel reservations (Draft Sales Orders), and return tracking (Malaysia Returns).

## 1. Domain Model Changes

### Product Entity
- **SafetyStock (double)**: The "安庫量" threshold.
- **IsOldEdition (bool)**: Flag to distinguish between `[舊]` and new books.
- **WholesalePrice (double)**: The standard 75% or custom calculation base.

### Warehouse Entity
- No changes needed to the entity, but system initialization will create:
    - `WH-MAIN`: Main sellable stock.
    - `WH-RETURNS`: Specifically for Malaysia or other channel returns.

## 2. Business Logic (CQRS/Services)

### Availability Calculation
The "True Available" stock for a product will be calculated as:
`Physical Stock (Sum of Transactions)` - `Safety Stock` - `Reserved Stock (Sum of Items in 'Draft' Sales Orders)`.

### Sales Order Lifecycle
- **Draft (Reserved)**: Items in a Draft Sales Order are "locked" and reduce the available count.
- **Confirmed (Fulfilled)**: Moves stock permanently and clears the reservation.
- **Cancelled**: Releases the reservation back to available stock.

## 3. UI/UX Features

### Distribution Dashboard (Horizontal Overview)
A new grid-view component matching the "種子村.xlsx" structure:
- **Columns**: Title, Total Stock, Safety Stock, Available, [Channel 1 Reserved], [Channel 2 Reserved], etc.
- **Integration**: Placed under the "Reports" or "Inventory" sidebar menu.

## 4. Implementation Strategy
1. **Migration**: Update Supabase schema with new fields.
2. **Data Import**: Script to import data from `種子村.xlsx`.
3. **Backend Logic**: Update `Recalculate` services to respect reservations.
4. **Frontend**: Build the new Distribution Grid.
