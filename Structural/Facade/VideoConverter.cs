namespace Facade
{
    public class VideoConverter
    {
        public void ConvertVideo(string fileName)
        {
            Video video = new Video(fileName);
            CodecFactory codecFactory = new CodecFactory();
            Codec codec = codecFactory.GetCodec(video.CodecType!);
            BitReader bitReader = new BitReader();
            Video convertedVideo = bitReader.Convert(video, codec);

            AudioFixer audioFixer = new AudioFixer();
            Video finalVideo = audioFixer.Fix(convertedVideo);
        }
    }
}