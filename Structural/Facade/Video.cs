namespace Facade
{
    public class Video
    {
        public string? Name { get; set; }

        public string? CodecType { get; set; }

        public Video(string? name)
        {
            Name = name;
            CodecType = name?.Substring(name.IndexOf('.') + 1);
        }
    }
}