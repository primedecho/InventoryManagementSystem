# Inventory Management System — Design

This document describes how the beginner-level console application will be built from `docs/Requirements.md`. It is a plan only. Application code is not implemented in this stage.

The design stays small: one product type, one in-memory collection, a console menu, and a handful of methods. No database, files, or extra packages are used.

## Application structure

The program is a .NET console application. Execution starts in `Program.cs`. A `Product` type holds one inventory item. A list holds every product for the current run.

```
InventoryManagementSystem/
├── Program.cs                 # Entry point, menu loop, and operation methods
├── Product.cs                 # Product model
├── InventoryManagementSystem.csproj
├── README.md
└── docs/
    ├── Requirements.md
    └── Design.md
```

Planned runtime pieces:

| Piece | Responsibility |
| --- | --- |
| `Main` flow in `Program.cs` | Create the inventory list, show the menu, and keep the program running until the user exits |
| `Product` | Store name, price, and stock quantity for one item |
| `List<Product>` | Hold all products in memory |
| Helper methods | Read input, find a product by name, and carry out each menu action |
| Console | Display the menu, prompts, confirmations, and error messages |

The user always returns to the menu after an operation. Data lives only while the process is running.

## Variables and data types

| Name | Type | Purpose |
| --- | --- | --- |
| `products` | `List<Product>` | In-memory inventory for the whole session |
| `choice` | `string` | Raw menu input from the user |
| `running` | `bool` | Controls the main menu loop; set to `false` on exit |
| `name` | `string` | Product name entered for add, sell, restock, or remove |
| `price` | `decimal` | Parsed selling price when adding a product |
| `quantity` | `int` | Parsed stock, sale, or restock amount |
| `product` | `Product?` | Result of a name lookup; `null` if the product is missing |
| `input` | `string` | Temporary raw console text before parsing |

Why these types:

- `string` for names and menu input, because the console always returns text.
- `decimal` for price, because money values should not use `double`.
- `int` for stock, because quantity is a whole number of units.
- `bool` for the keep-running flag and for validation results such as `TryParse`.
- `List<Product>` because the inventory grows and shrinks as products are added or removed.

Nullable reference types are enabled in the project, so lookup methods can return `Product?`.

## Product model and collection

### Product model

`Product` is a simple class with three properties that match the requirements:

```csharp
class Product
{
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
}
```

Rules for a valid product:

- `Name` is not null, empty, or whitespace.
- `Price` is greater than `0`.
- `StockQuantity` is `0` or greater. Adding a product may start at `0` or more. Selling must never leave a negative quantity.

Names are unique. Comparison is case-insensitive so `"Milk"` and `"milk"` are treated as the same product.

### Collection

```csharp
List<Product> products = new List<Product>();
```

A list is enough because the expected number of products is small. Lookup walks the list and compares names. A dictionary is unnecessary at this stage and would add extra concepts for a first console project.

The list starts empty. It changes only through add, sell, restock, and remove.

## Methods and their responsibilities

Each user action is a method. Shared work, such as reading a number or finding a product, is also a method so the same checks are not copied in several places.

| Method | Responsibility |
| --- | --- |
| `DisplayMenu` | Print the numbered menu: add, view, sell, restock, remove, exit |
| `AddProduct` | Read name, price, and quantity; validate them; reject a duplicate name; add a new `Product` |
| `ViewProducts` | Print every product, or a message if the list is empty |
| `SellProduct` | Find the product, read a sale quantity, refuse overselling, then reduce stock |
| `RestockProduct` | Find the product, read a restock quantity, then increase stock |
| `RemoveProduct` | Find the product and remove it from the list |
| `FindProductByName` | Search the list and return the matching product, or `null` |
| `ReadNonEmptyName` | Prompt until the user enters a usable product name |
| `ReadDecimal` | Prompt until the user enters a valid decimal; used for price |
| `ReadInt` | Prompt until the user enters a valid whole number; used for quantities and can be reused by the menu if the menu is numeric |

`Program` starts the list, then loops: display menu, read choice, dispatch to one of the methods above.

## Control structures and where they will be used

### `if` / `else if` / `else`

Conditions protect every operation. Planned uses:

- After reading a name: if the name is empty, show an error and ask again.
- After parsing price: if the value is missing or `<= 0`, reject it.
- After parsing quantity: if the value is missing or `<= 0` for sell/restock, or `< 0` for starting stock, reject it.
- In `AddProduct`: if `FindProductByName` already returns a product, refuse the duplicate.
- In sell, restock, and remove: if the lookup returns `null`, say the product was not found.
- In `SellProduct`: if requested quantity is greater than `StockQuantity`, refuse the sale; otherwise subtract.
- In `ViewProducts`: if the list count is `0`, print that the inventory is empty; otherwise print the products.
- After `TryParse`: if parsing failed, print that the input was not a valid number.

`else` is used when the happy path should run only after the failure cases have been ruled out, for example “product not found” versus “update stock”.

### `switch`

A `switch` statement (or switch expression) handles the menu choice after the main loop reads it. Each case calls one method:

| Choice | Action |
| --- | --- |
| `1` | `AddProduct` |
| `2` | `ViewProducts` |
| `3` | `SellProduct` |
| `4` | `RestockProduct` |
| `5` | `RemoveProduct` |
| `6` | Set `running` to `false` and exit the loop |
| default | Print that the choice is invalid and show the menu again |

`switch` is the right tool here because the program is choosing among a fixed set of menu options. Validation inside each operation stays in `if` / `else`, because those checks are yes/no rules rather than a list of commands.

## Loops and where they will be used

### Main menu loop

A `while (running)` loop keeps the application alive:

1. Display the menu.
2. Read the user’s choice.
3. Use `switch` to run the matching operation.
4. Repeat until the user chooses exit.

This satisfies the requirement that the user can perform several actions without restarting the program.

### Input retry loops

`while` loops are also used when reading values that must be valid:

- Keep asking for a product name while the name is empty.
- Keep asking for a price while `decimal.TryParse` fails or the price is not positive.
- Keep asking for a quantity while `int.TryParse` fails or the quantity is out of range.

These loops stop the program from crashing on bad input and match the reliability requirement.

### Display loop

`ViewProducts` uses a `foreach` loop to walk `products` and print each item’s name, price, and stock quantity. `FindProductByName` uses a `foreach` loop (or an equivalent search) to compare each product name with the requested name.

A `for` loop is optional. `foreach` is clearer for reading every product in the list.

## How the design demonstrates core C# constructs

The finished program is meant to show these language features in real use, not as isolated examples.

| Construct | Where it appears | Why it is there |
| --- | --- | --- |
| **Methods** | `DisplayMenu`, `AddProduct`, `ViewProducts`, `SellProduct`, `RestockProduct`, `RemoveProduct`, `FindProductByName`, and the input helpers | Each method has one job. The menu loop calls them instead of putting all logic in one block. |
| **Loops** | `while (running)` for the menu; `while` for invalid input; `foreach` to list or search products | The menu must repeat, bad input must be retried, and the inventory must be walked item by item. |
| **`if` / `else`** | Empty names, invalid prices and quantities, duplicate names, missing products, insufficient stock, empty inventory | Every business rule from the requirements is a condition with a success path and a failure path. |
| **`switch`** | Menu dispatch after the user enters a choice | The program selects one of six known commands, including a default branch for unknown input. |

Together: the **loop** shows the menu, the **switch** picks a **method**, and that method uses **if-else** (and sometimes another loop) to finish the task safely.

## Application flowchart

```mermaid
flowchart TD
    A[Start program] --> B[Create empty product list]
    B --> C[Display menu]
    C --> D[Read user choice]
    D --> E{Switch on choice}

    E -->|1 Add| F[Add product]
    E -->|2 View| G[View all products]
    E -->|3 Sell| H[Sell product]
    E -->|4 Restock| I[Restock product]
    E -->|5 Remove| J[Remove product]
    E -->|6 Exit| K[Set running to false]
    E -->|Other| L[Show invalid choice message]

    F --> C
    G --> C
    H --> C
    I --> C
    J --> C
    L --> C

    K --> M[End program]

    subgraph Add["Add product"]
        F1[Read and validate name] --> F2{Name already exists?}
        F2 -->|Yes| F3[Show duplicate error]
        F2 -->|No| F4[Read and validate price and quantity]
        F4 --> F5[Create Product and add to list]
    end

    subgraph View["View products"]
        G1{List empty?} -->|Yes| G2[Show empty inventory message]
        G1 -->|No| G3[foreach product: print name, price, stock]
    end

    subgraph Sell["Sell product"]
        H1[Find product by name] --> H2{Found?}
        H2 -->|No| H3[Show not found error]
        H2 -->|Yes| H4[Read sale quantity]
        H4 --> H5{Enough stock?}
        H5 -->|No| H6[Show insufficient stock error]
        H5 -->|Yes| H7[Reduce stock quantity]
    end

    subgraph Restock["Restock product"]
        I1[Find product by name] --> I2{Found?}
        I2 -->|No| I3[Show not found error]
        I2 -->|Yes| I4[Read restock quantity]
        I4 --> I5[Increase stock quantity]
    end

    subgraph Remove["Remove product"]
        J1[Find product by name] --> J2{Found?}
        J2 -->|No| J3[Show not found error]
        J2 -->|Yes| J4[Remove product from list]
    end
```

## Task-by-task implementation plan

Implementation happens in later stages. The order below builds the program from the inside out so each step can be compiled and checked by hand.

1. **Create the product model**  
   Add `Product.cs` with `Name`, `Price`, and `StockQuantity`. Confirm the project still builds.

2. **Create the in-memory inventory**  
   In `Program.cs`, replace the placeholder output with `List<Product> products = new List<Product>();`.

3. **Add input helper methods**  
   Implement `ReadNonEmptyName`, `ReadDecimal`, and `ReadInt` with retry loops and `if` checks for invalid values.

4. **Add product lookup**  
   Implement `FindProductByName` with a `foreach` search and case-insensitive name comparison.

5. **Implement add product**  
   Validate input, reject duplicates with `if`, create a `Product`, and add it to the list.

6. **Implement view products**  
   If the list is empty, print a message; otherwise use `foreach` to print every product.

7. **Implement sell product**  
   Look up the product, validate quantity, refuse a sale that exceeds stock, then reduce `StockQuantity`.

8. **Implement restock product**  
   Look up the product, validate quantity, then increase `StockQuantity`.

9. **Implement remove product**  
   Look up the product and remove it from the list, or report that it was not found.

10. **Build the menu**  
    Implement `DisplayMenu` and a `while (running)` loop. Use `switch` to call the matching method. Handle invalid choices in the default branch. Exit when the user chooses the exit option.

11. **Manual console test**  
    Add products, view them, sell, restock, remove, try bad input, try a missing product, and exit. Confirm stock never goes negative and the program does not crash.

12. **Keep the design constraints**  
    Do not add a database, file storage, extra packages, or features that are out of scope in `docs/Requirements.md`.

After these tasks, the application should meet the approved requirements while clearly using methods, loops, `if-else` statements, and `switch` statements.
