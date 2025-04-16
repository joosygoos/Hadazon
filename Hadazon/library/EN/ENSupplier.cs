using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library.EN
{
    internal class ENSupplier
    {
        private string id;
        private string email;
        private string name;
        private string password;
        public string Id
        {
            get { return id; }
            set { id = value; }
        }
        public string Email
        {
            get { return email; }
            set { email = value; }
        }
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public string Password
        {
            // potentially use hashing in the future and store hashed password
            get { return password; }
            set { password = value; }
        }
        public ENSupplier()
        {

        }
        public ENSupplier(string id, string email, string name, string password)
        {
            //Id = id;
            //Email = email;
            //Name = name;
            //Password = password;
            //Id = id;
            //Email = email;
            //Name = name;
            //Password = password; implement a hashing method here
        }
        public Create() { }
        public Read() { }
        public Update() { }
        public Delete() { }

    }
}
