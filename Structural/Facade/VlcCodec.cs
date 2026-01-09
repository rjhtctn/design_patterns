using System;

namespace Facade
{
    public class VlcCodec : Codec
    {
        string type = "vlc";
        public override void Decode(Video video)
        {
            Console.WriteLine("Decoding Vlc");
        }
    }
}