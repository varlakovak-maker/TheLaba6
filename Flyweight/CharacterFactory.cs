namespace TheLaba6.Flyweight
{
    public class CharacterFactory
    {
        private Dictionary<string, Character> _characters = new Dictionary<string, Character>();

        public Character GetCharacter(char symbol, string font, int fontSize)
        {
            string key = $"{symbol}_{font}_{fontSize}";

            if (!_characters.ContainsKey(key))
            {
                _characters[key] = new Character(symbol, font, fontSize);
                Console.WriteLine($"  [СОЗДАН] {key}");
            }
            else
            {
                Console.WriteLine($"  [ИЗ КЭША] {key}");
            }

            return _characters[key];
        }

        public int GetCount() => _characters.Count;
    }
}