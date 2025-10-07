using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using aplicacao_yotube.Models;
using Microsoft.EntityFrameworkCore;

namespace aplicacao_yotube.Context
{
    public class YoutubeDbContext : DbContext
    {
        public YoutubeDbContext(DbContextOptions<YoutubeDbContext> options) : base(options)
        {
            
        }

        public DbSet<Video> Videos { get; set; }
        
    }
}