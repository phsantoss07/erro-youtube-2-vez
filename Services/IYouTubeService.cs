using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using aplicacao_yotube.Models;

namespace aplicacao_yotube.Services
{
    public interface IYouTubeService
    {
        Task<Video> GetVideoDetailsAsync(string youtubeId);
    }
}