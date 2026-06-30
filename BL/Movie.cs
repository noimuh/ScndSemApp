using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineMate.BL
{
    public class Movie : IMediaItem
    {
        private string title;
        public string Title
        {
            get { return title; }
            set { title = value; }
        }
        public Movie(string title)
        {
            this.title = title;
        }
        public virtual string GetDescription()
        {
            return $"Movie: {title}";
        }
    }
}
