using System;
using System.Text;

namespace Decorator.ChristmasTree
{
    class MainApp
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            // Основа
            TreeComponent tree = new ChristmasTree();

            // Декоратори
            OrnamentsDecorator toys = new OrnamentsDecorator();
            GarlandDecorator lights = new GarlandDecorator();

            // Надягаємо декоратори

            // Іграшки
            toys.SetComponent(tree);

            // Гірлянда
            lights.SetComponent(toys);

            // Запуск
            lights.Operation();

            Console.Read();
        }
    }

    // Component (абстр. ял) 
    abstract class TreeComponent
    {
        public abstract void Operation();
    }

    // ConcreteComponent (норм. ял.)
    class ChristmasTree : TreeComponent
    {
        public override void Operation()
        {
            Console.WriteLine("Ялинка стоїть у кімнаті.");
        }
    }

    // --- Decorator (абстр. дек.)
    abstract class Decorator : TreeComponent
    {
        protected TreeComponent component;

        public void SetComponent(TreeComponent component)
        {
            this.component = component;
        }

        public override void Operation()
        {
            if (component != null)
            {
                component.Operation();
            }
        }
    }

    // ConcreteDecoratorA
    
    class OrnamentsDecorator : Decorator
    {
        
        private string toys = "кульки та зірочки";

        public override void Operation()
        {
            base.Operation(); 
            Console.WriteLine($"На ялинку повісили {toys}.");
        }
    }

    // ConcreteDecoratorB (Гірлянда) 
   
    class GarlandDecorator : Decorator
    {
        public override void Operation()
        {
            base.Operation(); //Ялинка+Іграшки
            Glow();           // Світіння 
        }

        
        void Glow()
        {
            Console.WriteLine("Гірлянда почала світитися різнокольоровими вогнями!");
        }
    }
}