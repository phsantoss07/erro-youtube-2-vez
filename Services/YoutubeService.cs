using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using aplicacao_yotube.Models;
using aplicacao_yotube.Services;
using Google.Apis.Services;
using Google.Apis.YouTube.v3;
using Microsoft.Extensions.Configuration;



namespace aplicacao_yotube.Services
{
    public class YoutubeService : IYouTubeService
    {
         private readonly string _apiKey;

        public YouTubeService(IConfiguration configuration)
        {
            _apiKey = configuration["GoogleApi:YouTubeApiKey"] 
                ?? throw new Exception("YouTube API Key não configurada. Verifique o appsettings.Development.json.");
        }

        public async Task<Video> GetVideoDetailsAsync(string youtubeId)
        {
            var youtubeService = new YouTubeService(new BaseClientService.Initializer()
            {
                ApiKey = _apiKey,
                ApplicationName = this.GetType().ToString()
            });

            var request = youtubeService.Videos.List("snippet");
            request.Id = youtubeId;

            var response = await request.ExecuteAsync();

            var videoItem = response.Items.FirstOrDefault();

            if (videoItem == null)
            {
                return null; 
            }

            var video = new Video
            {
                YoutubeId = youtubeId,
                Title = videoItem.Snippet.Title,
                Description = videoItem.Snippet.Description,
                ChannelTitle = videoItem.Snippet.ChannelTitle,
                
                // Trata a data de publicação, usando DateTimeOffset.MinValue como fallback
                PublishedAt = videoItem.Snippet.PublishedAtDateTimeOffset ?? DateTimeOffset.MinValue,
                
                // Pega a URL da miniatura de alta qualidade (high) para exibição
                ThumbnailUrl = videoItem.Snippet.Thumbnails.High.Url 
            };

            return video;
        }
    }
}