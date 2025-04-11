using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library
{
    public class ENWishList
    {
        private String name;
        private int total_products;
        public String Name
        {
            get { return name; }
            set { name = value; }
        }
        public int Total_products
        {
            get { return total_products; }
            set { total_products = value; }
        }
       
        public ENWishList()
        {
        }
        public ENWishList(string name,int total_products)
        {
        }
        public bool Create()
        {
            return true;
        }

        public bool Update()
        {
            return true;
        }

        public bool Delete()
        {
            return true;
        }

        public bool Read()
        {
            return true;
        }

        public bool addProductToWishList()
        {
            return true;
        }
        public bool deleteProductFromWishList()
        {
            return true;
        }
    }
}
