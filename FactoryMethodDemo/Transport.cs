using System;

namespace FactoryMethodDemo
{
    // Интерфейс транспорта
    public interface ITransport
    {
        void Move();
        void FuelUp();
    }

    // -------- Классы транспорта --------
    public class Car : ITransport
    {
        private string _model;
        private int _speed;

        public Car(string model, int speed)
        {
            _model = model;
            _speed = speed;
        }

        public void Move() => Console.WriteLine($"🚗 Автомобиль {_model} движется со скоростью {_speed} км/ч.");
        public void FuelUp() => Console.WriteLine("⛽ Заправляем автомобиль бензином.");
    }

    public class Motorcycle : ITransport
    {
        private string _model;
        private int _speed;

        public Motorcycle(string model, int speed)
        {
            _model = model;
            _speed = speed;
        }

        public void Move() => Console.WriteLine($"🏍️ Мотоцикл {_model} мчится со скоростью {_speed} км/ч.");
        public void FuelUp() => Console.WriteLine("⛽ Заправляем мотоцикл бензином.");
    }

    public class Plane : ITransport
    {
        private string _model;
        private int _speed;

        public Plane(string model, int speed)
        {
            _model = model;
            _speed = speed;
        }

        public void Move() => Console.WriteLine($"✈️ Самолёт {_model} летит со скоростью {_speed} км/ч.");
        public void FuelUp() => Console.WriteLine("⛽ Заправляем самолёт авиационным топливом.");
    }

    // Доп. транспорт – велосипед
    public class Bicycle : ITransport
    {
        private string _model;
        private int _speed;

        public Bicycle(string model, int speed)
        {
            _model = model;
            _speed = speed;
        }

        public void Move() => Console.WriteLine($"🚲 Велосипед {_model} едет со скоростью {_speed} км/ч.");
        public void FuelUp() => Console.WriteLine("♻️ Велосипед не требует топлива!");
    }
}

