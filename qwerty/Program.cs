using System;

class Program
{
    static void Main()
    {
        CoffeMashine machine = new CoffeMashine();
        Payment pay = new Payment();

        Console.WriteLine("Вітаємо у кавомашині ☕");
        if (!pay.InsertCard())
            return;

        bool work = true;
        while (work)
        {
            machine.TView();

            Console.WriteLine("\nВиберіть каву (введіть номер від 0 до 9):");
            int choice = int.Parse(Console.ReadLine());

            double price = machine.GetPrice(choice);

            if (pay.pay(price))
            {
                machine.GetDrink((CoffeType)choice);
            }

            Console.WriteLine("\nБажаєте ще одну покупку? (y/n)");
            string again = Console.ReadLine();
            if (again.ToLower() != "y") work = false;
        }

        Console.WriteLine("\nДякуємо за покупку!  Гарного дня!");
    }
}
