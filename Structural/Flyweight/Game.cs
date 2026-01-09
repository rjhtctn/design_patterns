using System.Collections.Generic;

namespace Flyweight
{
    public class Game
    {
        private readonly List<MovingParticle> _movingParticles = new List<MovingParticle>();
        private readonly ParticleFactory _particleFactory = new ParticleFactory();

        public void Shoot(Coordinate coordinate, Vector vector)
        {
            MovingParticle m = _particleFactory.GetParticle(new Skin(), new Theme(), coordinate, vector);
            _movingParticles.Add(m);
        }
    }
}