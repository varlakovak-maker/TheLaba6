using System.Drawing;
using TheLaba6.Bridge;
using TheLaba6.Decorator;
using TheLaba6.Flyweight;
using TheLaba6.Models;
using TheLaba6.Proxy;

namespace TheLaba6
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("========== Лабораторная работа №6 ==========");
            Console.WriteLine("Структурные паттерны проектирования");
            Console.WriteLine("=============================================\n");

            // Демонстрация Flyweight
            DemonstrateFlyweight();

            // Демонстрация Proxy
            DemonstrateProxy();

            // Демонстрация Bridge
            DemonstrateBridge();

            // Демонстрация Decorator
            DemonstrateDecorator();

            // Комплексная демонстрация
            DemonstrateFullDocument();

            Console.WriteLine("\n" + new string('=', 60));
            Console.WriteLine("\nДемонстрация завершена. Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        static void DemonstrateFlyweight()
        {
            Console.WriteLine("\n" + new string('=', 60));
            Console.WriteLine("1. ПАТТЕРН FLYWEIGHT (Приспособленец)");
            Console.WriteLine(new string('=', 60));
            Console.WriteLine("Назначение: Эффективное разделение большого количества мелких объектов\n");

            var factory = new CharacterFactory();

            Console.WriteLine("Создание символов:");
            Console.WriteLine("----------------------------------------");

            var charA1 = factory.GetCharacter('A', "Arial", 12);
            charA1.SetPosition(10, 20);

            var charA2 = factory.GetCharacter('A', "Arial", 12);
            charA2.SetPosition(15, 20);

            var charB1 = factory.GetCharacter('B', "Arial", 12);
            charB1.SetPosition(20, 20);

            var charA3 = factory.GetCharacter('A', "Times New Roman", 14);
            charA3.SetPosition(25, 20);

            Console.WriteLine($"\nРезультат:");
            Console.WriteLine($"Всего создано уникальных объектов: {factory.GetCount()}");
            Console.WriteLine("\nОтрисовка символов:");
            charA1.Draw();
            Console.WriteLine();
            charA2.Draw();
            Console.WriteLine();
            charB1.Draw();
            Console.WriteLine();
            charA3.Draw();
            Console.WriteLine();

            Console.WriteLine("\n✓ Пояснение: Символы 'A' с одинаковыми параметрами используют один объект в памяти");
        }

        static void DemonstrateProxy()
        {
            Console.WriteLine("\n\n" + new string('=', 60));
            Console.WriteLine("2. ПАТТЕРН PROXY (Заместитель)");
            Console.WriteLine(new string('=', 60));
            Console.WriteLine("Назначение: Отложенная загрузка и кэширование ресурсоёмких объектов\n");

            Console.WriteLine("Создание прокси-объектов (реальные изображения еще не загружены):");
            Console.WriteLine("----------------------------------------");

            var image1 = new ImageProxy("landscape.jpg");
            var image2 = new ImageProxy("portrait.png");
            var image3 = new ImageProxy("logo.png");

            Console.WriteLine("\nПервый вызов Draw() - происходит загрузка:");
            image1.Draw();
            Console.WriteLine();

            Console.WriteLine("\nВторой вызов Draw() для того же изображения - используется кэш:");
            image1.Draw();
            Console.WriteLine();

            Console.WriteLine("\nВызов Draw() для другого изображения:");
            image2.Draw();
            Console.WriteLine();

            Console.WriteLine("\n✓ Пояснение: Изображения загружаются только при первом обращении");
        }

        static void DemonstrateBridge()
        {
            Console.WriteLine("\n\n" + new string('=', 60));
            Console.WriteLine("3. ПАТТЕРН BRIDGE (Мост)");
            Console.WriteLine(new string('=', 60));
            Console.WriteLine("Назначение: Разделение абстракции и реализации для независимого изменения\n");

            var screenEngine = new ScreenRenderer();
            var printEngine = new PrintRenderer();

            Console.WriteLine("Создание фигур с разными способами отрисовки:");
            Console.WriteLine("----------------------------------------");

            var rectangle = new Bridge.Rectangle(screenEngine, 10, 20, 100, 50);
            var ellipse = new Ellipse(printEngine, 50, 60, 30, 40);
            var line = new Line(screenEngine, 0, 0, 80, 100);

            Console.WriteLine("\nОтрисовка на экране:");
            rectangle.Draw();
            line.Draw();

            Console.WriteLine("\nОтрисовка на печать:");
            ellipse.Draw();

            Console.WriteLine("\nПеремещение фигур:");
            rectangle.Move(5, 5);
            Console.WriteLine();
            ellipse.Move(-10, 10);
            Console.WriteLine();

            Console.WriteLine("\n✓ Пояснение: Фигуры и способы отрисовки можно изменять независимо");
        }

        static void DemonstrateDecorator()
        {
            Console.WriteLine("\n\n" + new string('=', 60));
            Console.WriteLine("4. ПАТТЕРН DECORATOR (Декоратор)");
            Console.WriteLine(new string('=', 60));
            Console.WriteLine("Назначение: Динамическое добавление функциональности объектам\n");

            var screenEngine = new ScreenRenderer();
            var simpleRectangle = new Bridge.Rectangle(screenEngine, 100, 100, 80, 60);

            Console.WriteLine("Базовый объект:");
            Console.WriteLine("----------------------------------------");
            simpleRectangle.Draw();

            Console.WriteLine("\nДобавление декораторов по отдельности:");
            Console.WriteLine("----------------------------------------");

            var bordered = new BorderDecorator(simpleRectangle, 3);
            Console.Write("С рамкой: ");
            bordered.Draw();
            Console.WriteLine();

            var shadowed = new ShadowDecorator(simpleRectangle, 5);
            Console.Write("С тенью: ");
            shadowed.Draw();
            Console.WriteLine();

            var transparent = new TransparencyDecorator(simpleRectangle, 70);
            Console.Write("С прозрачностью: ");
            transparent.Draw();
            Console.WriteLine();

            Console.WriteLine("\nКомбинирование нескольких декораторов:");
            Console.WriteLine("----------------------------------------");

            var fancyRectangle = new BorderDecorator(
                new ShadowDecorator(
                    new TransparencyDecorator(simpleRectangle, 50), 4), 2);
            Console.Write("С рамкой, тенью и прозрачностью: ");
            fancyRectangle.Draw();
            Console.WriteLine();

            Console.WriteLine("\n✓ Пояснение: Декораторы можно комбинировать в любом порядке");
        }

        static void DemonstrateFullDocument()
        {
            Console.WriteLine("\n\n" + new string('=', 60));
            Console.WriteLine("5. КОМПЛЕКСНАЯ ДЕМОНСТРАЦИЯ");
            Console.WriteLine(new string('=', 60));
            Console.WriteLine("Совместная работа всех паттернов в системе документа\n");

            var screenEngine = new ScreenRenderer();
            var document = new Document(screenEngine);
            var factory = new CharacterFactory();

            // Страница 1
            var page1 = document.CreatePage();
            Console.WriteLine("Страница 1:");
            Console.WriteLine("----------------------------------------");
            page1.Add(new ImageProxy("photo1.jpg"));
            page1.Add(new ImageProxy("photo2.jpg"));

            var circle = new Ellipse(screenEngine, 200, 150, 30, 30);
            page1.Add(new BorderDecorator(circle, 2));

            var charX = factory.GetCharacter('X', "Courier New", 14);
            charX.SetPosition(300, 400);
            page1.Add(charX);

            // Страница 2
            var page2 = document.CreatePage();
            Console.WriteLine("\nСтраница 2:");
            Console.WriteLine("----------------------------------------");

            var complexShape = new Bridge.Rectangle(screenEngine, 400, 300, 100, 80);
            page2.Add(new BorderDecorator(
                new ShadowDecorator(
                    new TransparencyDecorator(complexShape, 60), 5), 3));

            var charY = factory.GetCharacter('Y', "Arial", 12);
            charY.SetPosition(450, 350);
            page2.Add(charY);

            // Страница 3 (для печати)
            var page3 = document.CreatePage();
            Console.WriteLine("\nСтраница 3 (печать):");
            Console.WriteLine("----------------------------------------");

            var printEngine = new PrintRenderer();
            var printRectangle = new Bridge.Rectangle(printEngine, 50, 50, 200, 150);
            page3.Add(printRectangle);

            var printEllipse = new Ellipse(printEngine, 300, 200, 40, 60);
            page3.Add(new ShadowDecorator(printEllipse, 2));

            Console.WriteLine("\nРендеринг всего документа:");
            Console.WriteLine("----------------------------------------");
            document.RenderAll();
        }
    }
}