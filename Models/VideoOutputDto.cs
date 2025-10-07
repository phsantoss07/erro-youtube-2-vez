using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace aplicacao_yotube.Models
{
    public class VideoOutputDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Url { get; set; } 
        public string ThumbnailUrl { get; set; }
        public string ChannelTitle { get; set; }
        public DateTimeOffset PublishedAt { get; set; }
    }
}