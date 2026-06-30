using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineMate.BL
{
    public class Admin : BaseUser
    {
        public Admin() : base("Naima", "Naima123") { }
        public override string GetRole()
        {
            return "Administrator";
        }
        public override string GetWelcomeMessage()
        {
            return "Admin panel is ready. Welcome!";
        }
        public bool Login(string u, string p)
        {
            return u == Username && p == Password;
        }
    }
}
