using System;

public class Payment
{
    public int id { get; set; }
    public string cardnumber { get; set; }
    public int cv2 { get; set; }
    public DateTime DateOrder { get; set; }
    public double balance { get; set; }

    public bool pay(double sum)
    {
        if (balance >= sum)
        {
            balance -= sum;
            Console.WriteLine($"Оплата успішна . Списано {sum} грн з картки {cardnumber}");
            Console.WriteLine($"Залишок на картці: {balance} грн");
            return true;
        }
        else
        {
            Console.WriteLine($"Недостатньо коштів . На картці лише {balance} грн");
            return false;
        }
    }

    public bool InsertCard()
    {
        Console.WriteLine("Вставте картку (введіть номер картки): ");
        cardnumber = Console.ReadLine();

        Console.WriteLine("Введіть CVV (3 цифри): ");
        cv2 = int.Parse(Console.ReadLine());

        Console.WriteLine("Введіть баланс картки (грн): ");
        balance = double.Parse(Console.ReadLine());

        DateOrder = DateTime.Now;
        id = new Random().Next(1000, 9999);

        if (!string.IsNullOrEmpty(cardnumber) && cv2 > 99 && cv2 < 1000)
        {
            Console.WriteLine($"Картку прийнято . Баланс: {balance} грн");
            return true;
        }

        Console.WriteLine("Помилка картки ");
        return false;
    }
}
