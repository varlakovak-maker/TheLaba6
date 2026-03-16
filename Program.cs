namespace TheLaba6
{
    using System;
    using System.Collections.Generic;
    using System.Threading;

    // ========================================================
    // Базовые интерфейсы
    // ========================================================

    public interface IDrawable
    {
        void Draw();
    }

    public interface IImage : IDrawable
    {
        int GetWidth();
        int GetHeight();
    }

    // ========================================================
    // 1. ПАТТЕРН FLYWEIGHT (Приспособленец) - для символов
    // ========================================================

    // Конкретный приспособленец: хранит внутреннее состояние
    public class Character
    {
        // Внутреннее состояние (intrinsic) - разделяемое
        private char _symbol;
        private string _font;
        private int _fontSize;

        public Character(char symbol, string font, int fontSize)
        {
            _symbol = symbol;
            _font = font;
            _fontSize = fontSize;
        }

        // Метод отрисовки с внешним состоянием (координаты)
        public void Draw(int positionX, int positionY)
        {
            Console.WriteLine($"   [Flyweight] Символ '{_symbol}' (шрифт: {_font}, размер: {_fontSize}) на позиции ({positionX}, {positionY})");
        }

        public string GetKey() => $"{_symbol}_{_font}_{_fontSize}";
    }

    // Фабрика легковесов
    public class CharacterFactory
    {
        private Dictionary<string, Character> _characters = new Dictionary<string, Character>();

        public Character GetCharacter(char symbol, string font, int fontSize)
        {
            string key = $"{symbol}_{font}_{fontSize}";

            if (!_characters.ContainsKey(key))
            {
                _characters[key] = new Character(symbol, font, fontSize);
                Console.WriteLine($"   --> [Flyweight Factory] СОЗДАН новый символ: {key}");
            }
            else
            {
                Console.WriteLine($"   --> [Flyweight Factory] использование существующего символа: {key}");
            }
            return _characters[key];
        }

        public int GetCount() => _characters.Count;
    }

    // ========================================================
    // 2. ПАТТЕРН PROXY (Заместитель) - для изображений
    // ========================================================

    // Реальный объект (тяжелый)
    public class HighResolutionImage : IImage
    {
        private string _filename;
        private int _width;
        private int _height;

        public HighResolutionImage(string filename)
        {
            _filename = filename;
            Console.WriteLine($"      [HighResolutionImage] ЗАГРУЗКА {_filename}...");
            LoadFromDisk();
        }

        private void LoadFromDisk()
        {
            Thread.Sleep(1000); // Имитация долгой загрузки
            _width = 1920;
            _height = 1080;
            Console.WriteLine($"      [HighResolutionImage] ...загрузка {_filename} завершена ({_width}x{_height})");
        }

        public void Draw()
        {
            Console.WriteLine($"      [HighResolutionImage] Отрисовка изображения {_filename}");
        }

        public int GetWidth() => _width;
        public int GetHeight() => _height;
    }

    // Заместитель (Proxy)
    public class ImageProxy : IImage
    {
        private string _filename;
        private HighResolutionImage? _realImage;

        public ImageProxy(string filename)
        {
            _filename = filename;
            Console.WriteLine($"   [ImageProxy] Создан прокси для {_filename}");
        }

        private void EnsureLoaded()
        {
            if (_realImage == null)
            {
                Console.WriteLine($"   [ImageProxy] Требуется загрузка реального объекта!");
                _realImage = new HighResolutionImage(_filename);
            }
        }

        public void Draw()
        {
            Console.WriteLine($"   [ImageProxy] Вызов Draw()");
            EnsureLoaded();
            _realImage.Draw();
        }

        public int GetWidth()
        {
            Console.WriteLine($"   [ImageProxy] Вызов GetWidth()");
            EnsureLoaded();
            return _realImage.GetWidth();
        }

        public int GetHeight()
        {
            Console.WriteLine($"   [ImageProxy] Вызов GetHeight()");
            EnsureLoaded();
            return _realImage.GetHeight();
        }
    }

    // ========================================================
    // 3. ПАТТЕРН BRIDGE (Мост) - фигуры и способы отрисовки
    // ========================================================

    // Интерфейс реализатора (движок рендеринга)
    public interface IRenderingEngine
    {
        void BeginRender();
        void EndRender();
        void RenderRectangle(float x, float y, float width, float height);
        void RenderEllipse(float x, float y, float radiusX, float radiusY);
        void RenderLine(float x1, float y1, float x2, float y2);
    }

    // Конкретная реализация 1: Экранный рендеринг
    public class ScreenRenderer : IRenderingEngine
    {
        public void BeginRender() => Console.WriteLine("   [ScreenRenderer] Начало рендеринга");
        public void EndRender() => Console.WriteLine("   [ScreenRenderer] Конец рендеринга");
        public void RenderRectangle(float x, float y, float width, float height) =>
            Console.WriteLine($"   [ScreenRenderer] Прямоугольник ({x}, {y}) размер {width}x{height}");
        public void RenderEllipse(float x, float y, float radiusX, float radiusY) =>
            Console.WriteLine($"   [ScreenRenderer] Эллипс ({x}, {y}) радиусы {radiusX}, {radiusY}");
        public void RenderLine(float x1, float y1, float x2, float y2) =>
            Console.WriteLine($"   [ScreenRenderer] Линия от ({x1}, {y1}) до ({x2}, {y2})");
    }

    // Конкретная реализация 2: Рендеринг для печати
    public class PrintRenderer : IRenderingEngine
    {
        public void BeginRender() => Console.WriteLine("   [PrintRenderer] Начало подготовки к печати");
        public void EndRender() => Console.WriteLine("   [PrintRenderer] Конец подготовки к печати");
        public void RenderRectangle(float x, float y, float width, float height) =>
            Console.WriteLine($"   [PrintRenderer] Прямоугольник ({x},{y}) {width}x{height}");
        public void RenderEllipse(float x, float y, float radiusX, float radiusY) =>
            Console.WriteLine($"   [PrintRenderer] Эллипс ({x},{y}) радиусы {radiusX},{radiusY}");
        public void RenderLine(float x1, float y1, float x2, float y2) =>
            Console.WriteLine($"   [PrintRenderer] Линия ({x1},{y1})-({x2},{y2})");
    }

    // Абстракция: геометрическая фигура
    public abstract class GraphicObject : IDrawable
    {
        protected IRenderingEngine _engine;

        public GraphicObject(IRenderingEngine engine)
        {
            _engine = engine;
        }

        public abstract void Draw();
        public abstract void Move(float dx, float dy);
    }

    // Конкретные фигуры
    public class Rectangle : GraphicObject
    {
        private float _x, _y, _width, _height;

        public Rectangle(IRenderingEngine engine, float x, float y, float width, float height) : base(engine)
        {
            _x = x; _y = y; _width = width; _height = height;
        }

        public override void Draw()
        {
            _engine.RenderRectangle(_x, _y, _width, _height);
        }

        public override void Move(float dx, float dy)
        {
            _x += dx; _y += dy;
            Console.WriteLine($"   [Rectangle] Фигура перемещена на ({dx}, {dy})");
        }
    }

    public class Ellipse : GraphicObject
    {
        private float _x, _y, _radiusX, _radiusY;

        public Ellipse(IRenderingEngine engine, float x, float y, float radiusX, float radiusY) : base(engine)
        {
            _x = x; _y = y; _radiusX = radiusX; _radiusY = radiusY;
        }

        public override void Draw()
        {
            _engine.RenderEllipse(_x, _y, _radiusX, _radiusY);
        }

        public override void Move(float dx, float dy)
        {
            _x += dx; _y += dy;
            Console.WriteLine($"   [Ellipse] Фигура перемещена на ({dx}, {dy})");
        }
    }

    public class Line : GraphicObject
    {
        private float _x1, _y1, _x2, _y2;

        public Line(IRenderingEngine engine, float x1, float y1, float x2, float y2) : base(engine)
        {
            _x1 = x1; _y1 = y1; _x2 = x2; _y2 = y2;
        }

        public override void Draw()
        {
            _engine.RenderLine(_x1, _y1, _x2, _y2);
        }

        public override void Move(float dx, float dy)
        {
            _x1 += dx; _y1 += dy; _x2 += dx; _y2 += dy;
            Console.WriteLine($"   [Line] Фигура перемещена на ({dx}, {dy})");
        }
    }

    // ========================================================
    // 4. ПАТТЕРН DECORATOR (Декоратор) - добавление функциональности
    // ========================================================

    // Базовый класс декоратора
    public abstract class DrawableDecorator : IDrawable
    {
        protected IDrawable _wrappee;

        public DrawableDecorator(IDrawable wrappee)
        {
            _wrappee = wrappee;
        }

        public virtual void Draw()
        {
            _wrappee.Draw();
        }
    }

    // Декоратор рамки
    public class BorderDecorator : DrawableDecorator
    {
        private int _borderWidth;

        public BorderDecorator(IDrawable wrappee, int borderWidth) : base(wrappee)
        {
            _borderWidth = borderWidth;
        }

        public override void Draw()
        {
            base.Draw();
            Console.WriteLine($"      [BorderDecorator] + Рамка толщиной {_borderWidth}");
        }
    }

    // Декоратор тени
    public class ShadowDecorator : DrawableDecorator
    {
        public ShadowDecorator(IDrawable wrappee) : base(wrappee) { }

        public override void Draw()
        {
            base.Draw();
            Console.WriteLine($"      [ShadowDecorator] + Тень");
        }
    }

    // Декоратор прозрачности
    public class TransparencyDecorator : DrawableDecorator
    {
        private int _opacity;

        public TransparencyDecorator(IDrawable wrappee, int opacity) : base(wrappee)
        {
            _opacity = opacity;
        }

        public override void Draw()
        {
            base.Draw();
            Console.WriteLine($"      [TransparencyDecorator] + Прозрачность {_opacity}%");
        }
    }

    // ========================================================
    // ИНФРАСТРУКТУРА ДОКУМЕНТА
    // ========================================================

    public class Page
    {
        private List<IDrawable> _drawables = new List<IDrawable>();

        public void Add(IDrawable drawable)
        {
            _drawables.Add(drawable);
        }

        public void Render()
        {
            foreach (var d in _drawables)
            {
                d.Draw();
            }
        }
    }

    public class Document
    {
        private List<Page> _pages = new List<Page>();
        private IRenderingEngine _engine;

        public Document(IRenderingEngine engine)
        {
            _engine = engine;
        }

        public Page CreatePage()
        {
            var page = new Page();
            _pages.Add(page);
            return page;
        }

        public void RenderAll()
        {
            Console.WriteLine("\n=== НАЧАЛО РЕНДЕРИНГА ДОКУМЕНТА ===");
            _engine.BeginRender();

            for (int i = 0; i < _pages.Count; i++)
            {
                Console.WriteLine($"\n--- Страница {i + 1} ---");
                _pages[i].Render();
            }

            _engine.EndRender();
            Console.WriteLine("=== КОНЕЦ РЕНДЕРИНГА ДОКУМЕНТА ===\n");
        }
    }

    // ========================================================
    // КЛИЕНТСКИЙ КОД (MAIN)
    // ========================================================

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=============================================");
            Console.WriteLine("ЛАБОРАТОРНАЯ РАБОТА №6: СТРУКТУРНЫЕ ПАТТЕРНЫ");
            Console.WriteLine("=============================================\n");

            // ------------------------------------------------------
            // 1. ДЕМОНСТРАЦИЯ FLYWEIGHT
            // ------------------------------------------------------
            Console.WriteLine("=== ЧАСТЬ 1: FLYWEIGHT (работа с символами) ===\n");

            var charFactory = new CharacterFactory();

            Console.WriteLine("Создаем строку 'Hello' из символов:");
            var characters = new List<(Character, int, int)>
        {
            (charFactory.GetCharacter('H', "Arial", 12), 0, 0),
            (charFactory.GetCharacter('e', "Arial", 12), 15, 0),
            (charFactory.GetCharacter('l', "Arial", 12), 30, 0),
            (charFactory.GetCharacter('l', "Arial", 12), 45, 0), // Должен быть из кэша!
            (charFactory.GetCharacter('o', "Arial", 12), 60, 0),
            (charFactory.GetCharacter('!', "Times", 16), 75, 5)   // Новый символ
        };

            Console.WriteLine("\nОтрисовка строки:");
            foreach (var (ch, x, y) in characters)
            {
                ch.Draw(x, y);
            }

            Console.WriteLine($"\nВсего уникальных символов в фабрике: {charFactory.GetCount()}\n");
            Console.WriteLine("-----------------------------------------------\n");

            // ------------------------------------------------------
            // 2. ДЕМОНСТРАЦИЯ PROXY
            // ------------------------------------------------------
            Console.WriteLine("=== ЧАСТЬ 2: PROXY (ленивая загрузка изображений) ===\n");

            IImage image1 = new ImageProxy("фото_отдыха.jpg");
            IImage image2 = new ImageProxy("схема_проекта.png");

            Console.WriteLine("\nПрокси созданы, реальные изображения еще не загружены.");
            Console.WriteLine("Нажимаем Enter для первого обращения к image1...");
            Console.ReadLine(); // Ждем нажатия Enter

            Console.WriteLine("\nПервый вызов Draw() для фото_отдыха.jpg:");
            image1.Draw();

            Console.WriteLine("\nВторой вызов Draw() для фото_отдыха.jpg (должен использовать кэш):");
            image1.Draw();

            Console.WriteLine("\nЗапрашиваем ширину схема_проекта.png:");
            Console.WriteLine($"Ширина: {image2.GetWidth()} пикселей\n");
            Console.WriteLine("-----------------------------------------------\n");

            // ------------------------------------------------------
            // 3. ДЕМОНСТРАЦИЯ BRIDGE И DECORATOR
            // ------------------------------------------------------
            Console.WriteLine("=== ЧАСТЬ 3: BRIDGE и DECORATOR (документ с фигурами) ===\n");

            // Создаем документ с экранным рендерингом
            IRenderingEngine screenEngine = new ScreenRenderer();
            Document doc = new Document(screenEngine);

            // Страница 1: простые фигуры
            Page page1 = doc.CreatePage();
            Console.WriteLine("Добавляем фигуры на страницу 1:");

            page1.Add(new Rectangle(screenEngine, 10, 10, 100, 50));
            page1.Add(new Ellipse(screenEngine, 150, 30, 40, 25));
            page1.Add(new Line(screenEngine, 10, 100, 200, 100));
            page1.Add(new ImageProxy("график_продаж.jpg")); // Изображение через Proxy

            // Страница 2: декорированные фигуры
            Page page2 = doc.CreatePage();
            Console.WriteLine("\nДобавляем декорированные фигуры на страницу 2:");

            // Создаем фигуру и декорируем ее
            var plainRect = new Rectangle(screenEngine, 20, 20, 150, 80);
            IDrawable decorated1 = new BorderDecorator(plainRect, 3);
            decorated1 = new ShadowDecorator(decorated1);
            page2.Add(decorated1);

            // Декорируем эллипс прозрачностью
            var plainEllipse = new Ellipse(screenEngine, 200, 50, 50, 30);
            IDrawable decorated2 = new TransparencyDecorator(plainEllipse, 50);
            page2.Add(decorated2);

            // Комбинируем все декораторы сразу
            var plainLine = new Line(screenEngine, 50, 150, 250, 180);
            IDrawable decorated3 = new BorderDecorator(
                                       new ShadowDecorator(
                                       new TransparencyDecorator(plainLine, 30)), 5);
            page2.Add(decorated3);

            // Добавляем еще одно прокси-изображение с декоратором
            page2.Add(new BorderDecorator(new ImageProxy("логотип.png"), 2));

            // Рендерим весь документ
            doc.RenderAll();

            // ------------------------------------------------------
            // 4. ДЕМОНСТРАЦИЯ СМЕНЫ ДВИЖКА РЕНДЕРИНГА (BRIDGE)
            // ------------------------------------------------------
            Console.WriteLine("=== ЧАСТЬ 4: BRIDGE - смена движка рендеринга ===\n");

            IRenderingEngine printEngine = new PrintRenderer();
            Document doc2 = new Document(printEngine);

            Page page3 = doc2.CreatePage();
            page3.Add(new Rectangle(printEngine, 30, 30, 200, 100));
            page3.Add(new Ellipse(printEngine, 100, 150, 60, 40));

            Console.WriteLine("Документ для печати:");
            doc2.RenderAll();

            // ------------------------------------------------------
            // ИТОГИ
            // ------------------------------------------------------
            Console.WriteLine("\n=============================================");
            Console.WriteLine("ИТОГИ ДЕМОНСТРАЦИИ:");
            Console.WriteLine("=============================================");
            Console.WriteLine("✓ Flyweight - символы 'l' использовали общий объект");
            Console.WriteLine("✓ Proxy - изображения загружались только при первом обращении");
            Console.WriteLine("✓ Bridge - фигуры работают с разными движками рендеринга");
            Console.WriteLine("✓ Decorator - объекты получили рамку, тень и прозрачность");
            Console.WriteLine("=============================================");

            Console.WriteLine("\nНажмите Enter для завершения...");
            Console.ReadLine();
        }
    }
}
