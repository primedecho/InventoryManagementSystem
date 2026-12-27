List<Product> products = new List<Product>();
int nextProductId = 1;
bool running = true;

Console.WriteLine("Inventory Management System");
Console.WriteLine("Track products in memory for this session.");

while (running)
{
    DisplayMenu();
    string choice = ReadMenuChoice();

    switch (choice)
    {
        case "1":
            AddProduct();
            break;
        case "2":
            ViewProducts();
            break;
        case "3":
            SellProduct();
            break;
        case "4":
            RestockProduct();
            break;
        case "5":
            RemoveProduct();
            break;
        case "6":
            running = false;
            Console.WriteLine("Goodbye.");
            break;
        default:
            Console.WriteLine("Invalid choice. Please enter a number from 1 to 6.");
            break;
    }
}

void DisplayMenu()
{
    Console.WriteLine();
    Console.WriteLine("----- Menu -----");
    Console.WriteLine("1. Add product");
    Console.WriteLine("2. View all products");
    Console.WriteLine("3. Sell product");
    Console.WriteLine("4. Restock product");
    Console.WriteLine("5. Remove product");
    Console.WriteLine("6. Exit");
    Console.Write("Choose an option: ");
}

string ReadMenuChoice()
{
    string? input = Console.ReadLine();
    return input?.Trim() ?? string.Empty;
}

void AddProduct()
{
    Console.WriteLine();
    Console.WriteLine("Add a product");

    string name = ReadNonEmptyName();
    Product? existingProduct = FindProductByName(name);

    if (existingProduct != null)
    {
        Console.WriteLine($"A product named '{existingProduct.Name}' already exists with ID {existingProduct.Id}.");
        return;
    }
    else
    {
        decimal price = ReadPrice();
        int quantity = ReadQuantity("Enter starting stock quantity: ", allowZero: true);

        Product product = new Product(nextProductId, name, price, quantity);
        products.Add(product);
        nextProductId++;

        Console.WriteLine($"Added '{product.Name}' with ID {product.Id}.");
    }
}

void ViewProducts()
{
    Console.WriteLine();
    Console.WriteLine("Current inventory");

    if (products.Count == 0)
    {
        Console.WriteLine("The inventory is empty.");
    }
    else
    {
        foreach (Product product in products)
        {
            Console.WriteLine(
                $"ID: {product.Id} | Name: {product.Name} | Price: {product.Price:0.00} | Stock: {product.StockQuantity}");
        }
    }
}

void SellProduct()
{
    Console.WriteLine();
    Console.WriteLine("Sell a product");

    Product? product = ReadExistingProduct();
    if (product == null)
    {
        return;
    }
    else
    {
        int quantity = ReadQuantity("Enter quantity to sell: ", allowZero: false);

        if (quantity > product.StockQuantity)
        {
            Console.WriteLine(
                $"Not enough stock. '{product.Name}' has {product.StockQuantity} unit(s) available.");
        }
        else
        {
            product.StockQuantity -= quantity;
            Console.WriteLine(
                $"Sold {quantity} unit(s) of '{product.Name}'. Remaining stock: {product.StockQuantity}.");
        }
    }
}

void RestockProduct()
{
    Console.WriteLine();
    Console.WriteLine("Restock a product");

    Product? product = ReadExistingProduct();
    if (product == null)
    {
        return;
    }
    else
    {
        int quantity = ReadQuantity("Enter quantity to restock: ", allowZero: false);
        product.StockQuantity += quantity;
        Console.WriteLine(
            $"Restocked '{product.Name}' by {quantity} unit(s). Current stock: {product.StockQuantity}.");
    }
}

void RemoveProduct()
{
    Console.WriteLine();
    Console.WriteLine("Remove a product");

    Product? product = ReadExistingProduct();
    if (product == null)
    {
        return;
    }
    else
    {
        products.Remove(product);
        Console.WriteLine($"Removed '{product.Name}' (ID {product.Id}).");
    }
}

Product? ReadExistingProduct()
{
    if (products.Count == 0)
    {
        Console.WriteLine("The inventory is empty. Add a product first.");
        return null;
    }

    int id = ReadProductId();
    Product? product = FindProductById(id);

    if (product == null)
    {
        Console.WriteLine($"No product found with ID {id}.");
        return null;
    }
    else
    {
        return product;
    }
}

Product? FindProductById(int id)
{
    foreach (Product product in products)
    {
        if (product.Id == id)
        {
            return product;
        }
    }

    return null;
}

Product? FindProductByName(string name)
{
    foreach (Product product in products)
    {
        if (string.Equals(product.Name, name, StringComparison.OrdinalIgnoreCase))
        {
            return product;
        }
    }

    return null;
}

string ReadNonEmptyName()
{
    while (true)
    {
        Console.Write("Enter product name: ");
        string? input = Console.ReadLine();
        string name = input?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Product name cannot be empty.");
        }
        else
        {
            return name;
        }
    }
}

decimal ReadPrice()
{
    while (true)
    {
        Console.Write("Enter price: ");
        string? input = Console.ReadLine();

        if (!decimal.TryParse(input, out decimal price))
        {
            Console.WriteLine("Please enter a valid price.");
        }
        else if (price <= 0)
        {
            Console.WriteLine("Price must be greater than 0.");
        }
        else
        {
            return price;
        }
    }
}

int ReadQuantity(string prompt, bool allowZero)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();

        if (!int.TryParse(input, out int quantity))
        {
            Console.WriteLine("Please enter a whole number.");
        }
        else if (quantity < 0)
        {
            Console.WriteLine("Quantity cannot be negative.");
        }
        else if (!allowZero && quantity == 0)
        {
            Console.WriteLine("Quantity must be greater than 0.");
        }
        else
        {
            return quantity;
        }
    }
}

int ReadProductId()
{
    while (true)
    {
        Console.Write("Enter product ID: ");
        string? input = Console.ReadLine();

        if (!int.TryParse(input, out int id))
        {
            Console.WriteLine("Please enter a valid product ID.");
        }
        else if (id <= 0)
        {
            Console.WriteLine("Product ID must be greater than 0.");
        }
        else
        {
            return id;
        }
    }
}
