using CineMate.BL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineMate.DL
{
    public abstract class BaseFileService
    {
        protected abstract string UserPath { get; }
        protected abstract string MoviePath { get; }
        public abstract void SaveUsers(List<User> users);
        public abstract List<User> LoadUsers();
        public abstract void SaveMovies(List<Movie> movies);
        public abstract List<Movie> LoadMovies();
    }
}
