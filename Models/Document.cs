using TheLaba6.Bridge;
using TheLaba6.Decorator;

namespace TheLaba6.Models
{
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
                Console.WriteLine();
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
            _engine.BeginRender();
            for (int i = 0; i < _pages.Count; i++)
            {
                Console.WriteLine($"\n--- Страница {i + 1} ---");
                _pages[i].Render();
            }
            _engine.EndRender();
        }
    }
}