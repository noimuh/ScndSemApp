using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineMate.BL
{
    public class User : BaseUser, IWatchable
    {
        public List<Movie> Watchlist = new List<Movie>();
        public List<float> Ratings = new List<float>();
        public User(string u, string p)
            : base(u, p)
        {
        }
        public override string GetRole()
        {
            return "User";
        }
        public override string GetWelcomeMessage()
        {
            return $"Hey {Username}, your watchlist awaits!";
        }
        public bool AddMovie(Movie movie)
        {
            foreach (var m in Watchlist)
            {
                if (m.Title.Equals(movie.Title, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
            }
            Watchlist.Add(movie);
            Ratings.Add(0);
            return true;
        }
        public bool AddMovie(string title)
        {
            return AddMovie(new Movie(title));
        }
        public bool SearchMovie(string name)
        {
            foreach (var m in Watchlist)
            {
                if (m.Title.Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }
        public bool DeleteMovie(string name)
        {
            for (int i = 0; i < Watchlist.Count; i++)
            {
                if (Watchlist[i].Title.Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    Watchlist.RemoveAt(i);
                    Ratings.RemoveAt(i);
                    return true;
                }
            }
            return false;
        }
        public int CountMovies()
        {
            return Watchlist.Count;
        }
        public bool RateMovies(int index, float rating)
        {
            if (index < 0 || index >= Watchlist.Count)
                return false;
            if (rating < 1 || rating > 5)
                return false;
            Ratings[index] = rating;
            return true;
        }
    }
}
