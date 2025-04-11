using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library
{
    public class ENSocialMedia
    {
        private String name;
        private String url;
        
        public String Name
        {
            get { return name; }
            set { name = value; }
        }

        public String Url
        {
            get { return url; }
            set { url = value; }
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

        public bool ReadFirst() { }

        public bool ReadNext() { }

        public bool ReadPrev() { }
    }
}
