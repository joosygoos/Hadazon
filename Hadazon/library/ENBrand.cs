using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library
{
    public class ENBrand
    {
        private int id;
        private string name;

        public int ID {
            get { return id; }
            set { id = value; }
        }

        public string Name {
            get { return name; }
            set { name = value; }
        }

        public ENBrand(){}

        public ENBrand(int id, string name) { }

        

        public bool Create() { }

        public bool Update() { }

        public bool Delete() { }

        public bool Read() { }

        public bool ReadFirst() { }

        public bool ReadNext() { }


        public bool ReadPrev() { }
       


    }
}
