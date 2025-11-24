using System;

namespace FactoryMethodExample
{
    // Абстрактний клас творця
    public abstract class Creator
    {
        public abstract Product FactoryMethod(int type);
    }

    public class ConcreteCreator : Creator
    {
        public override Product FactoryMethod(int type)
        {
            switch (type)
            {
                // повертає об'єкт A, якщо type==1
                case 1: return new ConcreteProductA();
                // повертає об'єкт B, якщо type==2  
                case 2: return new ConcreteProductB();
                // !!! НОВЕ: повертає об'єкт C, якщо type==3
                case 3: return new ConcreteProductC();
                default: throw new ArgumentException("Invalid type.", "type");
            }
        }
    }

    public abstract class Product { } // абстрактний клас продукт

    // конкретні продукти з різною реалізацією
    public class ConcreteProductA : Product { }

    public class ConcreteProductB : Product { }

    // !!! НОВИЙ КЛАС ПРОДУКТУ !!!
    public class ConcreteProductC : Product { }

    class MainApp
    {
        static void Main()
        {
            // створюємо творця
            Creator creator = new ConcreteCreator();

            // !!! ЗМІНА: цикл тепер до 3, щоб створити і новий продукт
            for (int i = 1; i <= 3; i++)
            {
                // створюємо спочатку продукт з типом 1, потім 2, потім 3
                var product = creator.FactoryMethod(i);
                Console.WriteLine("Where id = {0}, Created {1} ", i, product.GetType());
            }
            Console.ReadKey();
        }
    }
}