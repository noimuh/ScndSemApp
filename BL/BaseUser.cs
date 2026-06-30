using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineMate.BL
{
    public abstract class BaseUser
    {
        private string username;
        private string password;
        public string Username
        {
            get { return username; }
            set { username = value; }
        }
        public string Password
        {
            get { return password; }
            set { password = value; }
        }
        public BaseUser(string u, string p)
        {
            username = u;
            password = p;
        }
        public abstract string GetRole();
        public virtual string GetWelcomeMessage()
        {
            return $"Welcome, {username}!";
        }
    }
}
