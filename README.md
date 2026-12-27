# Inventory Management System

A beginner-level C# .NET console application for tracking shop products. It was built for the Foundations of Coding Full-Stack Coursera course.

The program keeps inventory in memory for the current session. Each product has an ID, name, price, and stock quantity. A console menu lets the user add, view, sell, restock, and remove products.

## Features

- Add a product with a unique name, a price greater than 0, and a starting stock quantity of 0 or more
- View every product, including ID, name, price, and stock
- Sell units of an existing product without allowing stock to go below 0
- Restock an existing product
- Remove a product by ID
- Reject invalid menu choices, empty names, invalid prices, negative quantities, missing products, and duplicate names
- Store products in a `List<Product>` for the lifetime of the running program

Inventory data is not saved after the program exits. The project does not use a database or extra NuGet packages.

## Requirements

- [.NET 11 SDK](https://dotnet.microsoft.com/download)

## Running instructions

Clone the repository and open the project folder:

```bash
git clone https://github.com/primedecho/InventoryManagementSystem.git
cd InventoryManagementSystem
```

Build the application:

```bash
dotnet build
```

Run the application:

```bash
dotnet run
```

Use the numbered menu:

1. Add product
2. View all products
3. Sell product
4. Restock product
5. Remove product
6. Exit

## Project structure

```text
InventoryManagementSystem/
├── Program.cs                      # Menu loop and inventory operations
├── Product.cs                      # Product model
├── InventoryManagementSystem.csproj
├── README.md
├── .gitignore
└── docs/
    ├── Requirements.md             # Requirements, objectives, scope
    ├── Design.md                   # Design outline and flowchart
    └── Testing.md                  # Review notes and recorded test runs
```

`bin/` and `obj/` are build output folders. They are ignored by Git and are not part of the published source.

## Documentation

- [Requirements](docs/Requirements.md) — project overview, functional and non-functional requirements, objectives, scope, and limitations
- [Design](docs/Design.md) — application structure, data types, methods, control flow, loops, implementation plan, and Mermaid flowchart
- [Testing](docs/Testing.md) — review notes, recorded console scenarios, and fixes made during testing

## Grading criteria map

This section points to the files and methods that demonstrate each listed criterion.

### 1. Project requirements and objectives are documented

- File: `docs/Requirements.md`
- Requirements are in **Functional requirements** and **Non-functional requirements**
- Objectives are in **Project objectives**
- Scope is in **Project scope and limitations**

### 2. A design outline and application flowchart are included

- File: `docs/Design.md`
- Design outline: **Application structure**, **Variables and data types**, **Product model and collection**, **Methods and their responsibilities**, **Control structures and where they will be used**, **Loops and where they will be used**, and **Task-by-task implementation plan**
- Flowchart: **Application flowchart**, a Mermaid `flowchart TD` diagram

### 3. The application contains control structures

File: `Program.cs`

- `switch (choice)` in the main menu dispatches options `1` to `6` and handles unknown input in `default`
- `if` / `else if` / `else` appear in:
  - `AddProduct` — duplicate name check
  - `ViewProducts` — empty inventory versus product list
  - `SellProduct` — missing product, insufficient stock, successful sale
  - `RestockProduct` — missing product and overflow check
  - `RemoveProduct` — missing product versus successful removal
  - `ReadExistingProduct` — empty inventory and missing ID
  - `ReadNonEmptyName` — empty name
  - `ReadPrice` — invalid or non-positive price
  - `ReadQuantity` — invalid, negative, or zero quantity
  - `ReadProductId` — invalid or non-positive ID

### 4. The application contains loops

File: `Program.cs`

- `while (running)` keeps the menu running until the user exits
- `while (true)` retries invalid input in `ReadNonEmptyName`, `ReadPrice`, `ReadQuantity`, and `ReadProductId`
- `foreach` displays products in `ViewProducts`
- `foreach` searches the list in `FindProductById` and `FindProductByName`

### 5. The application defines and calls methods

File: `Product.cs`

- `Product` constructor sets `Id`, `Name`, `Price`, and `StockQuantity`

File: `Program.cs`

Defined methods:

- `DisplayMenu`
- `ReadMenuChoice`
- `AddProduct`
- `ViewProducts`
- `SellProduct`
- `RestockProduct`
- `RemoveProduct`
- `ReadExistingProduct`
- `FindProductById`
- `FindProductByName`
- `ReadNonEmptyName`
- `ReadPrice`
- `ReadQuantity`
- `ReadProductId`

The main menu loop calls `DisplayMenu`, `ReadMenuChoice`, `AddProduct`, `ViewProducts`, `SellProduct`, `RestockProduct`, and `RemoveProduct`. Those operation methods call the lookup and input helpers.
