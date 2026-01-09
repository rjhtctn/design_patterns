using System;

namespace Facade
{
    public class AudioFixer
    {
        public Video Fix(Video video)
        {
            Console.WriteLine("Fixing audio...");
            return video;
        }
    }
}