using System;

namespace Facade
{
    public class BitReader
    {
        public Video Convert(Video video, Codec codec)
        {
            Console.WriteLine("Converting video...");
            codec.Decode(video);
            return video;
        }
    }
}