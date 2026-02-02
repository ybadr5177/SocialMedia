namespace SocialMedia.Interface
{
    public interface IYouTubeService
    {
        Task<string> GetChannelVideosAsync();
    }
}
