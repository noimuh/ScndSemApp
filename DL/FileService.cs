using CineMate.BL;
using System.Collections.Generic;
using System.IO;

namespace CineMate.DL
{
    public class FileService : BaseFileService
    {
        protected override string UserPath { get; } = "users.txt";
        protected override string MoviePath { get; } = "movies.txt";
        public override void SaveUsers(List<User> users)
        {
            using (StreamWriter sw = new StreamWriter(UserPath))
            {
                foreach (var u in users)
                {
                    string data = "";
                    for (int i = 0; i < u.Watchlist.Count; i++)
                    {
                        data += u.Watchlist[i].Title + ":" + u.Ratings[i];
                        if (i != u.Watchlist.Count - 1)
                            data += "|";
                    }
                    sw.WriteLine($"{u.Username},{u.Password},{data}");
                }
            }
        }
        public override List<User> LoadUsers()
        {
            List<User> users = new List<User>();
            if (!File.Exists(UserPath))
                return users;

            foreach (var line in File.ReadAllLines(UserPath))
            {
                var parts = line.Split(',');
                if (parts.Length < 2) continue;
                User u = new User(parts[0], parts[1]);
                if (parts.Length > 2 && parts[2] != "")
                {
                    var movies = parts[2].Split('|');
                    foreach (var m in movies)
                    {
                        var data = m.Split(':');
                        if (data.Length < 2) continue;
                        u.Watchlist.Add(new Movie(data[0]));
                        if (float.TryParse(data[1], out float rating))
                            u.Ratings.Add(rating);
                        else
                            u.Ratings.Add(0);
                    }
                }
                users.Add(u);
            }
            return users;
        }
        public override void SaveMovies(List<Movie> movies)
        {
            using (StreamWriter sw = new StreamWriter(MoviePath))
            {
                foreach (var m in movies)
                    sw.WriteLine(m.Title);
            }
        }
        public override List<Movie> LoadMovies()
        {
            List<Movie> movies = new List<Movie>();
            if (!File.Exists(MoviePath))
                return movies;
            foreach (var line in File.ReadLines(MoviePath))
                movies.Add(new Movie(line));
            return movies;
        }
    }
}
