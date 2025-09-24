using System;

public enum CoffeType
{
    Espresso,
    Latte,
    Cappuccino,
    Americano,
    Mocha,
    Macchiato,
    FlatWhite,
    Ristretto,
    IrishCoffee,
    Doppio
}

public class CoffeMashine
{
    public string[] menu =
    {
        "Espresso (25 грн)", "Latte (40 грн)", "Cappuccino (35 грн)", "Americano (30 грн)", "Mocha (45 грн)",
        "Macchiato (35 грн)", "Flat White (38 грн)", "Ristretto (20 грн)", "Irish Coffee (50 грн)", "Doppio (28 грн)"
    };

    public double milkTanker = 2000;
    public double coffeeTanker = 1000;
    public double waterTanker = 5000;

    public double[] prices = { 25, 40, 35, 30, 45, 35, 38, 20, 50, 28 };

    public double GetPrice(int choice) => prices[choice];

    public bool GetDrink(CoffeType type)
    {
        switch (type)
        {
            case CoffeType.Espresso:
                return MakeDrink(10, 50, 0, "Espresso");

            case CoffeType.Latte:
                return MakeDrink(8, 50, 100, "Latte");

            case CoffeType.Cappuccino:
                return MakeDrink(8, 50, 80, "Cappuccino");

            case CoffeType.Americano:
                return MakeDrink(8, 150, 0, "Americano");

            case CoffeType.Mocha:
                return MakeDrink(10, 50, 120, "Mocha");

            case CoffeType.Macchiato:
                return MakeDrink(8, 40, 30, "Macchiato");

            case CoffeType.FlatWhite:
                return MakeDrink(10, 50, 80, "Flat White");

            case CoffeType.Ristretto:
                return MakeDrink(7, 30, 0, "Ristretto");

            case CoffeType.IrishCoffee:
                return MakeDrink(10, 100, 50, "Irish Coffee");

            case CoffeType.Doppio:
                return MakeDrink(18, 80, 0, "Doppio");
        }
        return false;
    }

    private bool MakeDrink(double coffee, double water, double milk, string name)
    {
        if (coffeeTanker >= coffee && waterTanker >= water && milkTanker >= milk)
        {
            coffeeTanker -= coffee;
            waterTanker -= water;
            milkTanker -= milk;

            Console.WriteLine($"Приготовано {name}");
            return true;
        }
        else
        {
            Console.WriteLine($"Недостатньо інгредієнтів для {name} ❌");
            return false;
        }
    }

    public bool TView()
    {
        Console.WriteLine("\nМеню кавомашини:");
        for (int i = 0; i < menu.Length; i++)
            Console.WriteLine($"{i}. {menu[i]}");
        return true;
    }
}
