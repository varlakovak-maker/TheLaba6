using TheLaba6.Decorator;

namespace TheLaba6.Flyweight
{
    public class Character : IDrawable
    {
        private char _symbol;
        private string _font;
        private int _fontSize;
        private int _positionX;
        private int _positionY;

        public Character(char symbol, string font, int fontSize)
        {
            _symbol = symbol;
            _font = font;
            _fontSize = fontSize;
        }

        public void SetPosition(int x, int y)
        {
            _positionX = x;
            _positionY = y;
        }

        public void Draw()
        {
            Console.Write($"  Символ: '{_symbol}', шрифт: {_font}, размер: {_fontSize}, позиция: ({_positionX}, {_positionY})");
        }
    }
}