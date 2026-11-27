namespace TwitchDownloaderCore.TwitchObjects.Gql
{
    public class VideoOwner
    {
        public string id { get; set; }
        public string displayName { get; set; }
        public string login { get; set; }
    }

    public class VideoInfo
    {
        public string title { get; set; }
        public List<string> thumbnailURLs { get; set; }
        public DateTime createdAt { get; set; }
        public int lengthSeconds { get; set; }
        public VideoOwner owner { get; set; }
        public int viewCount { get; set; }
        public Game game { get; set; }
        /// <remarks>
        /// Some values, such as newlines, are repeated twice for some reason.
        /// This can be filtered out with: <code>description?.Replace("  \n", "\n").Replace("\n\n", "\n").TrimEnd()</code>
        /// </remarks>
        public string description { get; set; }
        public string status { get; set; }
        /// <summary>
        /// If the video is of a past broadcast, it's an ARCHIVE.
        /// When the video is a subsection of a past broadcast, it's a HIGHLIGHT.
        /// (Legacy) When the video is directly uploaded to Twitch via the upload tool, it's an UPLOAD.
        /// When the video is directly uploaded to Twitch via the video manager, it's a PREMIERE_UPLOAD.
        /// When a video has been premiered on Twitch and is saved, it's a PAST_PREMIERE.
        /// </summary>
        public string broadcastType { get; set; }
        public string seekPreviewsURL { get; set; }
    }

    public class VideoData
    {
        public VideoInfo video { get; set; }
    }

    public class GqlVideoResponse
    {
        public VideoData data { get; set; }
        public Extensions extensions { get; set; }
    }
}
