# Inventory Management System — Requirements

This document describes what the beginner-level C# console application **InventoryManagementSystem** must do. It is written so a new developer can understand the project before any application code is implemented.

## Project overview

InventoryManagementSystem is a simple console application that helps a small shop keep track of products. A user works from a text menu in the terminal. Each product has a **name**, a **price**, and a **stock quantity**.

The program stores all products in memory while it is running. When the program exits, that data is gone. The project is meant for learning core C# skills: console input and output, variables and types, conditions, loops, methods, collections, and basic validation.

The application uses only the .NET base class libraries. It does not use a database, files for persistence, or extra NuGet packages.

## Functional requirements

The application must let a user manage a list of products from the console.

### Product data

Each product must store:

| Field | Description |
| --- | --- |
| Name | A non-empty text name that identifies the product |
| Price | A positive decimal amount representing the selling price |
| Stock quantity | A whole number of units currently available; it cannot be negative |

### Required operations

1. **Add a product**  
   The user can add a new product by entering a name, price, and starting stock quantity.  
   The program must reject missing names, invalid prices, and invalid quantities.  
   Product names should be unique so each item can be found later.

2. **Sell a product**  
   The user can sell units of an existing product.  
   The program must reduce the stock quantity by the number sold.  
   The program must refuse a sale when the product does not exist, the quantity is invalid, or there is not enough stock.

3. **Restock a product**  
   The user can add units to an existing product.  
   The program must increase the stock quantity by the number restocked.  
   The program must refuse a restock when the product does not exist or the quantity is invalid.

4. **View all products**  
   The user can display every product currently in the inventory, including name, price, and stock quantity.  
   If the inventory is empty, the program should say so clearly.

5. **Remove a product**  
   The user can remove a product from the inventory.  
   The program must refuse removal when the product does not exist.

### User interaction

- The program must present a simple menu of the operations above, plus an option to exit.
- After each operation, the user should be able to choose another action without restarting the program.
- Invalid menu choices and invalid numeric input must produce a clear message instead of crashing.
- The program should confirm successful operations with a short message.

### Data handling

- All products must be kept in memory for the lifetime of the running program, for example in a list or dictionary.
- Looking up a product by name is enough for this version of the application.

## Non-functional requirements

- **Simplicity:** The design stays at beginner level. Prefer clear methods and readable names over extra layers of architecture.
- **Usability:** Messages, prompts, and the menu must be easy to follow in a console window.
- **Reliability:** Bad input must not crash the program. The application should keep running until the user chooses to exit.
- **Correctness:** Stock quantity must stay consistent after sales, restocks, additions, and removals.
- **Performance:** In-memory storage is enough. The expected number of products is small.
- **Portability:** The program must build and run as a standard .NET console application.
- **Maintainability:** Source code should be organised so later stages can extend it without rewriting everything.
- **Dependencies:** Use the .NET SDK and standard libraries only. Do not add databases, ORMs, web frameworks, or third-party packages.
- **Security and privacy:** This is a local learning project. It does not need user accounts, encryption, or network access.

## Project objectives

- Build a working console inventory tool that supports the five required product operations.
- Practise C# fundamentals in a complete, small program.
- Learn how to gather requirements, then implement them in later stages.
- Keep the first version focused so each feature can be understood, tested by hand, and explained.
- Produce documentation that a beginner can follow alongside the code.

## Project scope and limitations

### In scope

- A single-user console application.
- Adding products with name, price, and stock quantity.
- Selling, restocking, viewing, and removing products.
- Basic input validation and error messages.
- In-memory storage for the current program session.
- Manual testing from the terminal.

### Out of scope and limitations

- Persistent storage: no database, and no saving to files in this version.
- Multiple users, login, or role-based access.
- Graphical or web user interfaces.
- Barcode scanning, suppliers, purchase orders, invoices, or reporting.
- Automatic product identifiers beyond looking up by name, unless a later stage adds them for teaching purposes.
- Currency conversion, tax calculation, and payment processing. A sale only changes stock.
- Concurrent use: one person runs one instance of the program.
- Data recovery after the program closes. Inventory is lost when the process ends.
- External packages, services, or cloud hosting.

These limits keep the project suitable for a first C# console application and avoid unnecessary complexity.
