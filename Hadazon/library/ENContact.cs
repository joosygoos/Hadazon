using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library
{
    public class ENContact
    {
        private string country;
        private int telephone;
        private string email;


        public string Country
        {
            get { return country; }
            set { country = value; }
        }

        public int Telephone
        {
            get { return telephone; }
            set { telephone = value; }
        }

        public string Email
        {
            get { return email; }
            set { email = value; }
        }

        public ENContact() { }

        public ENContact(string country, int telephone, string email) { }

        public bool Create() { }

        public bool Update() { }

        public bool Delete() { }

        public bool Read() { }

        public bool ReadFirst() { }

        public bool ReadNext() { }

        public bool ReadPrev() { }


    }
}
