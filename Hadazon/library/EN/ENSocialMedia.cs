using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library.EN
{
    public class ENSocialMedia
    {
        private string name;
        private string url;
        private string username;
        private string password;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string Url
        {
            get { return url; }
            set { url = value; }
        }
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


        public ENSocialMedia()
        {

        }

        public ENSocialMedia(string name, string url)
        {

        }
        public bool Create() { }

        public bool Update() { }

        public bool Delete() { }

        public bool Read() { }


    }
}
