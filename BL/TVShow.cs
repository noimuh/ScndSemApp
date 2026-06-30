using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineMate.BL
{
    public class TVShow : Movie
    {
        private int seasons;
        public int Seasons
        {
            get {  return seasons; }
            set { seasons = value; }
        }
        public TVShow(string  title, int seasons) : base(title)
        {
            this.seasons = seasons;
        }
        public override string GetDescription()
        {
            return $"TV Show {Title} ({seasons} season/s)";
        }
    }
}
