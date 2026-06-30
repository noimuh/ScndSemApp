using CineMate.BL;
using CineMate.DL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineMate.UI
{
    public class AppState
    {
        private FileService fileService = new FileService();
        public List<User> Users { get; set; } = new List<User>();
        public List<Movie> Movies { get; set; } = new List<Movie>();
        public Admin AdminObj { get; private set; } = new Admin();

        public AppState()
        {
            Users = fileService.LoadUsers();
            Movies = fileService.LoadMovies();
            if (Movies.Count == 0)
            {
                string[] defaults = { "Toy Story", "Finding Nemo", "Frozen", "Shrek",
                                      "Cars", "Moana", "Zootopia", "Kung Fu Panda" };
                foreach (var m in defaults)
                    Movies.Add(new Movie(m));
                fileService.SaveMovies(Movies);
            }
        }
        public void SaveUsers()
        {
            fileService.SaveUsers(Users);
        }
        public void SaveMovies()
        {
            fileService.SaveMovies(Movies);
        }
        public bool MovieExistsInSystem(string title)
        {
            foreach (var m in Movies)
                if (m.Title.Equals(title, System.StringComparison.OrdinalIgnoreCase))
                    return true;
            return false;
        }
    }
}
