using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library.EN
{
    public class ENBrand
    {
        private int id;
        private string name;
        private int quality;

        public int ID
        {
            get { return id; }
            set { id = value; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public int Quality
        {
            get { return quality; }
            set { quality = value; }
        }

        public ENBrand() { }

        public ENBrand(int id, string name) { }



        public bool Create() { }

        public bool Update() { }

        public bool Delete() { }

        public bool Read() { }

    }
}
