using System;

class Restaurant
{
    static int subtotal = 0;

    static void Main(string[] args)
    {
        Console.WriteLine("========================================");
        Console.WriteLine("    Welcome to Our Restaurant!");
        Console.WriteLine("========================================");
        Console.WriteLine();

        bool ordering = true;

        while (ordering)
        {
            Console.WriteLine("What do you want to buy?");
            Console.WriteLine("1. Chicken");
            Console.WriteLine("2. Mutton");
            Console.WriteLine("3. Beef");
            Console.WriteLine("4. Dessert");
            Console.Write("\nEnter your choice (1-4): ");

            string categoryInput = Console.ReadLine();

            switch (categoryInput)
            {
                case "1":
                    ShowChickenMenu(0);
                    break;
                case "2":
                    ShowChickenMenu(150);
                    break;
                case "3":
                    ShowChickenMenu(100);
                    break;
                case "4":
                    ShowDessertMenu();
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please try again.\n");
                    continue;
            }

            Console.Write("\nHave you completed your order? (yes/no): ");
            string done = Console.ReadLine().Trim().ToLower();

            if (done == "yes")
            {
                ordering = false;
            }
            else
            {
                Console.WriteLine("\nNo problem! Let's continue ordering.\n");
            }
        }

        // Delivery charge
        int deliveryCharge = 200;
        int grandTotal = subtotal + deliveryCharge;

        Console.WriteLine("\n========================================");
        Console.WriteLine("           YOUR BILL");
        Console.WriteLine("========================================");
        Console.WriteLine($"  Subtotal       : Rs. {subtotal}");
        Console.WriteLine($"  Delivery Charge: Rs. {deliveryCharge}");
        Console.WriteLine("----------------------------------------");
        Console.WriteLine($"  Grand Total    : Rs. {grandTotal}");
        Console.WriteLine("========================================");

        Console.Write("\nDo you confirm your order? (yes/no): ");
        string confirm = Console.ReadLine().Trim().ToLower();

        if (confirm == "yes")
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine("  This is your bill: Rs. " + grandTotal);
            Console.WriteLine("  Thanks for choosing us!");
            Console.WriteLine("  Enjoy your meal!");
            Console.WriteLine("========================================");
        }
        else
        {
            Console.WriteLine("\nOrder cancelled. We hope to see you again!");
        }

        Console.ReadLine();
    }

    static void ShowChickenMenu(int offset)
    {
        string category = offset == 0 ? "Chicken" : (offset == 150 ? "Mutton" : "Beef");
        Console.WriteLine($"\n--- {category} Menu ---");
        Console.WriteLine("1. {0} Biryani    (Small: {1}, Medium: {2}, Full: {3})",
            category, 150 + offset, 250 + offset, 300 + offset);
        Console.WriteLine("2. {0} Karahi     (Small: {1}, Medium: {2}, Full: {3})",
            category, 250 + offset, 350 + offset, 450 + offset);
        Console.WriteLine("3. {0} Shami Kabab  (Each: {1})",
            category, 100 + offset);
        Console.WriteLine("4. {0} Reshmi Kabab (Each: {1})",
            category, 300 + offset);
        Console.WriteLine("5. {0} Pulao      (Small: {1}, Medium: {2}, Full: {3})",
            category, 200 + offset, 300 + offset, 400 + offset);
        Console.WriteLine("6. {0} Qorma      (Small: {1}, Medium: {2}, Full: {3})",
            category, 300 + offset, 400 + offset, 500 + offset);

        Console.Write("\nChoose an item (1-6): ");
        string itemInput = Console.ReadLine();

        switch (itemInput)
        {
            case "1": ChooseSize(category + " Biryani", 150 + offset, 250 + offset, 300 + offset); break;
            case "2": ChooseSize(category + " Karahi", 250 + offset, 350 + offset, 450 + offset); break;
            case "3": AddItem(category + " Shami Kabab (Each)", 100 + offset); break;
            case "4": AddItem(category + " Reshmi Kabab (Each)", 300 + offset); break;
            case "5": ChooseSize(category + " Pulao", 200 + offset, 300 + offset, 400 + offset); break;
            case "6": ChooseSize(category + " Qorma", 300 + offset, 400 + offset, 500 + offset); break;
            default:
                Console.WriteLine("Invalid item choice.");
                break;
        }
    }

    static void ChooseSize(string itemName, int small, int medium, int full)
    {
        Console.WriteLine($"\n--- Choose size for {itemName} ---");
        Console.WriteLine($"1. Small  - Rs. {small}");
        Console.WriteLine($"2. Medium - Rs. {medium}");
        Console.WriteLine($"3. Full   - Rs. {full}");
        Console.Write("Enter size (1-3): ");

        string sizeInput = Console.ReadLine();

        switch (sizeInput)
        {
            case "1": AddItem(itemName + " (Small)", small); break;
            case "2": AddItem(itemName + " (Medium)", medium); break;
            case "3": AddItem(itemName + " (Full)", full); break;
            default:
                Console.WriteLine("Invalid size choice.");
                break;
        }
    }

    static void ShowDessertMenu()
    {
        Console.WriteLine("\n--- Dessert Menu ---");
        Console.WriteLine("1. Kheer        - Rs. 250");
        Console.WriteLine("2. Ice Cream    - Rs. 200");
        Console.WriteLine("3. Gulab Jamun  - Rs. 150");

        Console.Write("\nChoose a dessert (1-3): ");
        string dessertInput = Console.ReadLine();

        switch (dessertInput)
        {
            case "1": AddItem("Kheer", 250); break;
            case "2": AddItem("Ice Cream", 200); break;
            case "3": AddItem("Gulab Jamun", 150); break;
            default:
                Console.WriteLine("Invalid dessert choice.");
                break;
        }
    }

    static void AddItem(string name, int price)
    {
        subtotal += price;
        Console.WriteLine($"\n✓ Added: {name} - Rs. {price}");
        Console.WriteLine($"  Running total: Rs. {subtotal}");
    }
}
