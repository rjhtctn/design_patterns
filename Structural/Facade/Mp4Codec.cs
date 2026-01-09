using System;

namespace Facade
{
    public class Mp4Codec : Codec
    {
        string type = "mp4";
        public override void Decode(Video video)
        {
            Console.WriteLine("Decoding Mp4");
        }
    }
}