namespace Facade
{
    public abstract class Codec
    {
        string? type;

        public abstract void Decode(Video video);
    }
}