namespace Flyweight
{
    public class Particle
    {
        public Skin Skin { get; }
        public Theme Theme { get; }

        public Particle(Skin skin, Theme theme)
        {
            Skin = skin;
            Theme = theme;
        }
    }
}