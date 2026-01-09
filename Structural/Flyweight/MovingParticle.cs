namespace Flyweight
{
    public class MovingParticle : Particle
    {
        public Coordinate Coordinate { get; set; }
        public Vector Vector { get; set; }

        public MovingParticle(Skin skin, Theme theme, Coordinate coordinate, Vector vector)
            : base(skin, theme) 
        {
            Coordinate = coordinate;
            Vector = vector;
        }
    }
}