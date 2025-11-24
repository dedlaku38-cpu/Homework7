using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypeFigure
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            // 1. Прямокутник
            IFigure figure = new Rectangle(10, 20);
            IFigure clonedFigure = figure.Clone();
            figure.GetInfo();
            clonedFigure.GetInfo();

            // 2. Коло
            figure = new Circle(15);
            clonedFigure = figure.Clone();
            figure.GetInfo();
            clonedFigure.GetInfo();

            // 3. !!! НОВЕ: Трикутник !!!
            figure = new Triangle(3, 4, 5); // Створюємо трикутник зі сторонами 3, 4, 5
            clonedFigure = figure.Clone();  // Клонуємо його

            Console.WriteLine("\n--- Тест Трикутника ---");
            figure.GetInfo();       // Інфо оригіналу
            clonedFigure.GetInfo(); // Інфо клону

            Console.Read();
        }
    }

    // Інтерфейс Прототипу
    interface IFigure
    {
        IFigure Clone();
        void GetInfo();
    }

    // Прямокутник
    class Rectangle : IFigure
    {
        int width;
        int height;
        public Rectangle(int w, int h)
        {
            width = w;
            height = h;
        }
        public IFigure Clone()
        {
            return new Rectangle(this.width, this.height);
        }
        public void GetInfo()
        {
            Console.WriteLine("Прямокутник довжиною {0} та шириною {1}", height, width);
        }
    }

    // Коло
    class Circle : IFigure
    {
        int radius;
        public Circle(int r)
        {
            radius = r;
        }
        public IFigure Clone()
        {
            return new Circle(this.radius);
        }
        public void GetInfo()
        {
            Console.WriteLine("Круг радіусом {0}", radius);
        }
    }

    // !!! НОВИЙ КЛАС: Трикутник !!!
    class Triangle : IFigure
    {
        int side1;
        int side2;
        int side3;

        public Triangle(int s1, int s2, int s3)
        {
            side1 = s1;
            side2 = s2;
            side3 = s3;
        }

        // Реалізація клонування
        public IFigure Clone()
        {
            // Створюємо НОВИЙ об'єкт, але передаємо туди ТІ Ж самі параметри
            return new Triangle(this.side1, this.side2, this.side3);
        }

        public void GetInfo()
        {
            Console.WriteLine("Трикутник зі сторонами {0}, {1}, {2}", side1, side2, side3);
        }
    }
}