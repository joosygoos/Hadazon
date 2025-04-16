using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library.EN
{
    internal class ENSize
    {
        private char size;
        private string description;
        public char Size
        {
            get { return size; }
            set { size = value; }
        }
        public string Description
        {
            get { return description; }
            set { description = value; }
        }
        public ENSize() { }
        public ENSize(char size, string description) { }

        public Create() { }
        public Read() { }
        public Update() { }
        public Delete() { }

    }
}
