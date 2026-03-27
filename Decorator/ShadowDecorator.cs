namespace TheLaba6.Decorator
{
    public class ShadowDecorator : DrawableDecorator
    {
        private int _shadowSize;

        public ShadowDecorator(IDrawable wrappee, int shadowSize) : base(wrappee)
        {
            _shadowSize = shadowSize;
        }

        public override void Draw()
        {
            base.Draw();
            Console.Write($" [Тень: {_shadowSize}px]");
        }
    }
}