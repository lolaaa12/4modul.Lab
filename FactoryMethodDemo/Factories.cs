using System;

namespace FactoryMethodDemo
{
    // Абстрактная фабрика
    public abstract class TransportFactory
    {
        public abstract ITransport CreateTransport(string model, int speed);
    }

    // -------- Конкретные фабрики --------
    public class CarFactory : TransportFactory
    {
        public override ITransport CreateTransport(string model, int speed) => new Car(model, speed);
    }

    public class MotorcycleFactory : TransportFactory
    {
        public override ITransport CreateTransport(string model, int speed) => new Motorcycle(model, speed);
    }

    public class PlaneFactory : TransportFactory
    {
        public override ITransport CreateTransport(string model, int speed) => new Plane(model, speed);
    }

    public class BicycleFactory : TransportFactory
    {
        public override ITransport CreateTransport(string model, int speed) => new Bicycle(model, speed);
    }
}
