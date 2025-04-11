using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

ENComment: int:id ENUser: user ENProduct: product

namespace library
{
    internal class ENComment
    {
        private int id;
        private ENUser user;
        private ENProduct product;
        private string comment;
        private DateTime date;
        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        public ENUser User
        {
            get { return user; }
            set { user = value; }
        }
        public ENProduct Product
        {
            get { return product; }
            set { product = value; }
        }
        public string Comment
        {
            get { return comment; }
            set { comment = value; }
        }
        public DateTime Date
        {
            get { return date; }
            set { date = value; }
        }

        public ENComment() { }
        public ENComment(int id, ENUser user, ENProduct product, string comment, DateTime date) { }

        public bool Create() { }

        public bool Update() { }

        public bool Delete() { }

        public bool Read() { }

        public bool ReadFirst() { }
        public bool ReadNext() { }

        public bool ReadPrev() { }



    }
}
