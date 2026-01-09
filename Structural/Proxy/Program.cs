using System;

namespace Proxy
{
    public class Program
    {
        static void Main(string[] args)
        {
            string? url = Console.ReadLine();

            IYoutubeService youtubeService = new YoutubeService();
            IYoutubeService cachedYoutubeService = new CachedYoutubeService(youtubeService);

            if (url != null)
            {
                cachedYoutubeService.GetVideo(url);
            }
        }
    }
}