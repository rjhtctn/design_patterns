using System;

namespace Facade
{
    public class CodecFactory
    {
        public Codec GetCodec(string type)
        {
            switch(type)
            {
                case "mp4":
                    return new Mp4Codec();
                case "vlc":
                    return new VlcCodec();
                default:
                    throw new ArgumentException("Invalid codec type: " + type);
            }
        }
    }
}