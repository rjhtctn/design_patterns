using System;
using System.Collections.Generic;
using System.Linq;

namespace Flyweight
{
    public class ParticleFactory
    {
        private readonly List<Particle> _particles = new List<Particle>();

        public MovingParticle GetParticle(Skin skin, Theme theme, Coordinate coordinate, Vector vector)
        {
            var particle = _particles.FirstOrDefault(p => p.Skin == skin && p.Theme == theme);

            if (particle == null)
            {
                particle = new Particle(skin, theme);
                _particles.Add(particle);
                Console.WriteLine("Hafızaya yeni bir görsel (Skin/Theme) kaydedildi.");
            }

            return new MovingParticle(particle.Skin, particle.Theme, coordinate, vector);
        }
    }
}