using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


//ENOrderLine: int:id ENOrder: order ENProduct: product float: amount float: totalPrice
namespace library
{
    internal class ENOrderLine
    {

        private int id;
        private ENOrder order;
        private ENProduct product;
        private float amount;
        private float totalPrice;
        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        public ENOrder Order
        {
            get { return order; }
            set { order = value; }
        }
        public ENProduct Product
        {
            get { return product; }
            set { product = value; }
        }
        public float Amount
        {
            get { return amount; }
            set { amount = value; }
        }
        public float TotalPrice
        {
            get { return totalPrice; }
            set { totalPrice = value; }
        }
        public ENOrderLine() { }
        public ENOrderLine(int id, ENOrder order, ENProduct product, float amount, float totalPrice) { }


        public bool Create() { }

        public bool Update() { }

        public bool Delete() { }

        public bool Read() { }

        public bool ReadFirst() { }

        public bool ReadNext() { }

        public bool ReadPrev() { }
      

    }
}
