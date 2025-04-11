using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library
{
    internal class ENOrder
    {
        private int numOrder;
        private ENUser user;
        private DateTime orderDate;
        private List<ENProduct> product_list;
        private float total_price;
        public int NumOrder
        {
            get { return numOrder; }
            set { numOrder = value; }
        }
        public ENUser User
        {
            get { return user; } 
            set { user = value; }
        }
        public DateTime OrderDate
        {
            get { return orderDate; }
            set { orderDate = value; }
        }
        public List<ENProduct> Product_list
        {
            get { return product_list; }
            set { product_list = value; }
        }
        public float TotalPrice
        {
            get { return total_price; }
            set { total_price = value; }
        }
        public ENOrder()
        {

        }

        public ENOrder(int numOrder, ENUser user, DateTime orderDate)
        {
            
        }
        public bool Create() { }

        public bool Update() { }

        public bool Delete() { }

        public bool Read() { }

        public bool ReadFirst() { }

        public bool ReadNext() { }

        public bool ReadPrev() { }
    }
}
