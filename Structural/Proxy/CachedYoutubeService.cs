using System.Collections.Generic;

namespace Proxy
{
    public class CachedYoutubeService : IYoutubeService
    {
        IYoutubeService _youtubeService;

        public CachedYoutubeService(IYoutubeService youtubeService)
        {
            _youtubeService = youtubeService;
        }

        Dictionary<string, Video> cache = new Dictionary<string, Video>();

        public Video GetVideo(string url)
        {
            if (cache.ContainsKey(url)) return cache[url];

            Video video = _youtubeService.GetVideo(url);
            cache.Add(url, video);
            return video;
        }
    }
}