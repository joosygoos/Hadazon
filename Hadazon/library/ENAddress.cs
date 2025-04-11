using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library
{
    internal class ENAddress
    {

        private int id;
        private string country;
        private string city;
        private string street;
        private int number;
        private int door;
        private int postal_code;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        public string Country
        {
            get { return country; }
            set { country = value; }
        }


        public string City
        {
            get { return city; }
            set { city = value; }
        }


        public string Street
        {
            get { return street; }
            set { street = value; }
        }



        public int Number
        {
            get { return number; }
            set { number = value; }
        }



        public int Door
        {
            get { return door; }
            set { door = value; }
        }


        public int PostalCode
        {
            get { return postal_code; }
            set { postal_code = value; }
        }



        public ENAddress() { }
        public ENAddress(int id, string country, string city, string street, int number, int door, int postal_code) { }

        public bool Create() { }

        public bool Update() { }

        public bool Delete() { }

        public bool Read() { }

        public bool ReadFirst() { }

        public bool ReadNext() { }

        public bool ReadPrev() { }








    }


}