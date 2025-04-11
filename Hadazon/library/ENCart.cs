using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace library
{
    internal class ENCart
    {
        private int code;
        private ENUser user;
        private List<ENProduct> product_list;
        private float total_price;
        public int Code
        {
            get { return code; }
            set { code = value; }
        }
        public ENUser User
        {
            get { return user; }
            set { user = value; }
        }
        public List<ENProduct> Product_list
        {
            get { return product_list; }
            set {  product_list = value; }
        }
        public float Total_price
        {
            get { return total_price; }
            set { total_price = value; }
        }
        public ENCart()
        {

        }
        public ENCart(int code, ENUser user, List<ENProduct> product_list, float total_price)
        {
            
        }
        public bool Create() { }

        public bool Update() { }

        public bool Delete() { }

        public bool Read() { }
        
        public bool proceedToCheckout() { }

        public bool addProductToCart() { }
        public bool deleteProductFromCart() { } 
    }
}
