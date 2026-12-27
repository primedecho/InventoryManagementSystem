# Inventory Management System — Testing

This document records the review of the console application against `docs/Requirements.md` and `docs/Design.md`. Tests were run from the terminal with `dotnet run`. The application was rebuilt after the fixes below and the same scenarios were repeated.

## Review summary

The implementation already supported the required menu operations, in-memory `List<Product>` storage, input validation for prices and quantities, and protection against overselling. Two defects were found during review and then fixed:

1. Restocking could overflow `int` and leave a negative stock quantity.
2. If console input ended, the menu treated the missing line as an invalid choice and looped forever.

No unhandled exceptions were observed during the menu tests. Invalid numbers are rejected with `TryParse` instead of throwing.

Lookup by product ID is intentional. The original design used product names, and the later implementation stage added IDs. Names remain unique, and the product list shows each ID.

## Test scenarios and actual results

### 1. Empty inventory

**Steps:** View products, then try sell, restock, and remove before adding anything.

**Expected:** The program says the inventory is empty and does not crash.

**Actual result:** Pass.

- View displayed `The inventory is empty.`
- Sell, restock, and remove each displayed `The inventory is empty. Add a product first.`
- The menu returned after each attempt.

### 2. Invalid menu selections

**Steps:** Enter a blank line, `abc`, `0`, `7`, `-1`, and `1.5`, then exit with `6`.

**Expected:** Each invalid choice shows a message and the menu is shown again.

**Actual result:** Pass. Every invalid value printed `Invalid choice. Please enter a number from 1 to 6.` Option `6` printed `Goodbye.` and ended the program.

### 3. Add product validation, including negative prices

**Steps:** Add a product with an empty name, price `abc`, price `-1`, price `0`, valid price `2.50`, starting quantity `-4`, then quantity `10`. Try to add `milk` again and view the list.

**Expected:** Empty names, non-numeric prices, prices that are not greater than 0, and negative quantities are rejected. Duplicate names are rejected. A valid product is stored.

**Actual result:** Pass.

- Empty name: `Product name cannot be empty.`
- Price `abc`: `Please enter a valid price.`
- Prices `-1` and `0`: `Price must be greater than 0.`
- Quantity `-4`: `Quantity cannot be negative.`
- Valid add: `Added 'Milk' with ID 1.`
- Duplicate `milk`: `A product named 'Milk' already exists with ID 1.`
- View: `ID: 1 | Name: Milk | Price: 2.50 | Stock: 10`

### 4. Invalid product IDs

**Steps:** Add Bread with stock 5. Sell using ID `abc`, `0`, `-2`, and `99`.

**Expected:** Non-numeric and non-positive IDs are rejected. A missing ID is reported. Stock stays unchanged.

**Actual result:** Pass.

- `abc`: `Please enter a valid product ID.`
- `0` and `-2`: `Product ID must be greater than 0.`
- `99`: `No product found with ID 99.`

The same ID checks were repeated for restock and remove.

### 5. Sell more products than are available

**Steps:** With Bread stock at 5, sell quantity `0`, then `8`. Then sell `-1`, then `2`. View the list.

**Expected:** Zero and negative sale quantities are rejected. A sale larger than stock is refused. A valid sale reduces stock.

**Actual result:** Pass.

- Quantity `0`: `Quantity must be greater than 0.`
- Quantity `8`: `Not enough stock. 'Bread' has 5 unit(s) available.`
- Quantity `-1`: `Quantity cannot be negative.`
- Quantity `2`: `Sold 2 unit(s) of 'Bread'. Remaining stock: 3.`
- View confirmed stock `3`.

A second sale of 2 left stock at 1, which confirmed that stock stays consistent across operations.

### 6. Sell when stock is zero

**Steps:** Add Water with starting stock `0`, then try to sell 1 unit.

**Expected:** Starting stock of 0 is allowed. The sale is refused and stock stays 0.

**Actual result:** Pass. The program printed `Not enough stock. 'Water' has 0 unit(s) available.` View still showed stock `0`.

### 7. Restock validation and successful restock

**Steps:** Add Eggs with stock 0. Restock with `0`, `-2`, `abc`, then `4`. Restock missing ID `99`. Restock ID 1 by 4 again. View the list.

**Expected:** Invalid restock quantities are rejected. A missing product is reported. Valid restocks increase stock.

**Actual result:** Pass.

- `0`: `Quantity must be greater than 0.`
- `-2`: `Quantity cannot be negative.`
- `abc`: `Please enter a whole number.`
- First valid restock: stock became `4`
- ID `99`: `No product found with ID 99.`
- Second valid restock: stock became `8`

### 8. Remove product

**Steps:** Remove with ID `abc`, `0`, and a missing ID, then remove the existing product and view the list.

**Expected:** Invalid or missing IDs are refused. A valid remove deletes the product.

**Actual result:** Pass. After a successful remove, view displayed `The inventory is empty.`

### 9. Remove a product and add the same name again

**Steps:** Add Tea as ID 1, remove ID 1, add Tea again.

**Expected:** The name can be reused after removal. The new product receives the next ID.

**Actual result:** Pass. The second Tea was added with ID 2 and stock 6.

### 10. Restock overflow

**Steps:** Add Rice with stock 1, then restock by `2147483647`.

**Expected:** Stock must never become negative.

**Actual result before the fix:** Fail. The program printed `Restocked 'Rice' by 2147483647 unit(s). Current stock: -2147483648.`

**Actual result after the fix:** Pass. The program printed `Restock would exceed the maximum stock quantity.` View still showed stock `1`.

### 11. Console input ending before Exit

**Steps:** View the empty inventory, then close the input stream without choosing option 6.

**Expected:** The program should stop instead of looping.

**Actual result before the fix:** Fail. `Console.ReadLine()` returned `null`, the menu treated that as an invalid choice, and the program printed the menu forever.

**Actual result after the fix:** Pass. The program printed `Input ended. Goodbye.` and exited with code 0.

A second end-of-input test started Add product, entered the name `Milk`, then closed input at the price prompt. After the fix, the program printed `Input ended.` and exited instead of repeating `Please enter a valid price.`

## Fixes

### Restock overflow

`StockQuantity` is an `int`. Adding a large restock quantity wrapped the value to a negative number, which broke the rule that stock cannot be negative.

`RestockProduct` now checks whether the new quantity would exceed `int.MaxValue`. If it would, the restock is refused and the existing stock is left unchanged.

### End of input

The input helpers originally retried whenever `TryParse` failed or a name was empty. A `null` line from `Console.ReadLine()` looks like failed input, so those loops never finished. The menu had the same problem: a missing line became an empty choice.

The menu and the name, price, quantity, and ID readers now treat `null` as the end of input. The current operation stops, the main loop ends, and the program exits cleanly.

## Build

After the fixes:

```text
dotnet build
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

The project still uses only the .NET console libraries. No extra packages, database, or persistence were added.
