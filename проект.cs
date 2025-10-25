using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Пополните баланс: ");
        decimal balance = decimal.Parse(Console.ReadLine());
        string userInput;

        do
        {
            Console.WriteLine("Ваша ставка: ");
            decimal stavka = decimal.Parse(Console.ReadLine());
            Random random = new Random();
            Random random2 = new Random();
            Random random3 = new Random();
            double a = random.Next(8);
            double b = random2.Next(8);
            double c = random3.Next(8);

            do
            {
                if (stavka > balance)
                {
                    Console.WriteLine("недостаточно средств ");
                    Console.WriteLine("Ваша ставка: ");
                    stavka = decimal.Parse(Console.ReadLine());
                }
            } while (stavka > balance);

            do
            {
                if (stavka <= 0)
                {
                    Console.WriteLine("Ошибка:Введите положительное число");
                    Console.WriteLine("Ваша ставка: ");
                    stavka = decimal.Parse(Console.ReadLine());
                }
            } while (stavka <= 0);

            Console.WriteLine(a + " " + b + " " + c);
            bool result = a == b && b == c;
            if (result)
            {
                Console.WriteLine("УРА ПОБЕДА!");
                balance += stavka * 10;
                Console.WriteLine(balance);
            }
            else
            {
                Console.WriteLine("банан");
                balance -= stavka;
                Console.WriteLine(balance);
            }
            Console.WriteLine("нажмите любую клавишу для продолжения: ");
            userInput = Console.ReadLine();
            if (balance <= 0)
            {
                userInput = "~~~";
                Console.WriteLine("ВЫ ВСЕ ПРОИГРАЛИ(((");
            }

        } while (userInput != "~~~");
    }
}



