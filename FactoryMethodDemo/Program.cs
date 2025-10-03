using System;
using FactoryMethodDemo;

class Program
{
    static void Main()
    {
        Console.WriteLine("Выберите тип транспорта:");
        Console.WriteLine("1 - Автомобиль");
        Console.WriteLine("2 - Мотоцикл");
        Console.WriteLine("3 - Самолёт");
        Console.WriteLine("4 - Велосипед");
        Console.Write("> ");

        int choice = int.Parse(Console.ReadLine() ?? "1");

        Console.Write("Введите модель: ");
        string model = Console.ReadLine() ?? "DefaultModel";

        Console.Write("Введите скорость (км/ч): ");
        int speed = int.Parse(Console.ReadLine() ?? "100");

        TransportFactory factory;

        switch (choice)
        {
            case 1:
                factory = new CarFactory();
                break;
            case 2:
                factory = new MotorcycleFactory();
                break;
            case 3:
                factory = new PlaneFactory();
                break;
            case 4:
                factory = new BicycleFactory();
                break;
            default:
                Console.WriteLine("Некорректный выбор. Создаем автомобиль по умолчанию.");
                factory = new CarFactory();
                break;
        }

        ITransport transport = factory.CreateTransport(model, speed);

        Console.WriteLine("\n--- Действия транспорта ---");
        transport.FuelUp();
        transport.Move();

        Console.WriteLine("\n✅ Программа завершена.");
    }
}

