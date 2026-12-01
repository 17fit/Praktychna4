using System;
using System.Collections.Generic;

class Product
{
    public string Name;
    public int Price;
    public int Quantity;

    public Product(string name, int price, int quantity)
    {
        Name = name;
        Price = price;
        Quantity = quantity;
    }
}

class Customer
{
    public int CardNumber;
    public int Money;
    public int StartMoney;
    public int ItemsBought;
    public int MoneySpent;

    public Customer(Random rnd)
    {
        CardNumber = rnd.Next(1, 1001);
        Money = rnd.Next(1000, 10001);
        StartMoney = Money;
    }

    public void Pay(int price)
    {
        Money -= price;
        MoneySpent += price;
        ItemsBought++;
    }
}

struct ShopStatistics
{
    public int Profit;
    public int MostItemsCard;
    public int MostItems;
    public int MostSpentCard;
    public int MostSpent;
}

class Shop
{
    public List<Product> Products = new List<Product>();
    public int Profit;
    private Random rnd;

    public Shop(Random random)
    {
        rnd = random;

        Products.Add(new Product("Хліб", 25, 30));
        Products.Add(new Product("Молоко", 40, 25));
        Products.Add(new Product("Яйця", 70, 20));
        Products.Add(new Product("Шоколад", 80, 15));
        Products.Add(new Product("Олія", 90, 12));
        Products.Add(new Product("Чай", 120, 15));
        Products.Add(new Product("Сир", 150, 10));
        Products.Add(new Product("Риба", 220, 8));
        Products.Add(new Product("М'ясо", 250, 8));
        Products.Add(new Product("Кава", 300, 10));
    }

    public bool SellRandomProduct(Customer customer)
    {
        List<Product> available = new List<Product>();

        foreach (Product product in Products)
        {
            if (product.Quantity > 0 && product.Price <= customer.Money)
            {
                available.Add(product);
            }
        }

        if (available.Count == 0)
        {
            return false;
        }

        Product chosen = available[rnd.Next(available.Count)];

        chosen.Quantity--;
        customer.Pay(chosen.Price);
        Profit += chosen.Price;

        return true;
    }

    public ShopStatistics GetStatistics(List<Customer> customers)
    {
        ShopStatistics stats = new ShopStatistics();
        stats.Profit = Profit;

        foreach (Customer customer in customers)
        {
            if (customer.ItemsBought > stats.MostItems)
            {
                stats.MostItems = customer.ItemsBought;
                stats.MostItemsCard = customer.CardNumber;
            }

            if (customer.MoneySpent > stats.MostSpent)
            {
                stats.MostSpent = customer.MoneySpent;
                stats.MostSpentCard = customer.CardNumber;
            }
        }

        return stats;
    }

    public int TotalQuantity()
    {
        int total = 0;

        foreach (Product product in Products)
        {
            total += product.Quantity;
        }

        return total;
    }
}

static class ShopSimulation
{
    public static void Run()
    {
        Random rnd = new Random();

        int count = Input.ReadInt("Введіть кількість покупців: ", 1, 1000);

        List<Customer> customers = new List<Customer>();

        for (int i = 0; i < count; i++)
        {
            customers.Add(new Customer(rnd));
        }

        Shop shop = new Shop(rnd);

        Console.WriteLine();
        Console.WriteLine("Покупці до початку покупок:");
        foreach (Customer customer in customers)
        {
            Console.WriteLine("Картка №" + customer.CardNumber + ", гроші: " + customer.StartMoney);
        }

        bool someoneBought = true;

        while (someoneBought)
        {
            someoneBought = false;

            foreach (Customer customer in customers)
            {
                if (shop.SellRandomProduct(customer))
                {
                    someoneBought = true;
                }
            }
        }

        Console.WriteLine();
        Console.WriteLine("Результати покупців:");
        foreach (Customer customer in customers)
        {
            Console.WriteLine("Картка №" + customer.CardNumber +
                              ": куплено товарів " + customer.ItemsBought +
                              ", витрачено " + customer.MoneySpent +
                              ", залишилось " + customer.Money);
        }

        ShopStatistics stats = shop.GetStatistics(customers);

        Console.WriteLine();
        Console.WriteLine("Прибуток магазину: " + stats.Profit);

        if (stats.MostItems == 0)
        {
            Console.WriteLine("Ніхто нічого не купив");
        }
        else
        {
            Console.WriteLine("Найбільше товарів купив покупець з карткою №" + stats.MostItemsCard +
                              " (" + stats.MostItems + " шт.)");
            Console.WriteLine("Найбільше грошей витратив покупець з карткою №" + stats.MostSpentCard +
                              " (" + stats.MostSpent + ")");
        }

        Console.WriteLine("Залишилось товарів у магазині: " + shop.TotalQuantity());
    }
}