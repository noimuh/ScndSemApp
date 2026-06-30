using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineMate.BL
{
    public interface IWatchable
    {
        bool AddMovie(Movie movie);
        bool DeleteMovie(string name);
        int CountMovies();
    }
}
