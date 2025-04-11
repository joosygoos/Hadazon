using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library
{
    public class ENCategory
    {
        private int id;
        private string name;
        private string description;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string Description
        {
            get { return description; }
            set { description = value; }
        }

        public ENCategory() { }

        public ENCategory(int id, string name, string description) { }

        public bool Create() { }

        public bool Update() { }

        public bool Delete() { }

        public bool Read() { }

        public bool ReadFirst() { }

        public bool ReadNext() { }


        public bool ReadPrev() { }


    }
}
