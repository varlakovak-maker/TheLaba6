using TheLaba6.Decorator;

namespace TheLaba6.Proxy
{
    public interface IImage : IDrawable
    {
        int GetWidth();
        int GetHeight();
    }
}