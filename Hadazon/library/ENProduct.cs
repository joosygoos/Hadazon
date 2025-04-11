using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library
{
    public class ENProduct
    {
        private int id;
        private string name;
        private float price;
        private int category_id;
        private string description;
        private int brand_id;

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

        public float Price
        {
            get { return price; }
            set { price = value; }
        }

        public int Category_id
        {
            get { return category_id; }
            set { category_id = value; }
        }

        public string Description
        {
            get { return description; }
            set { description = value; }
        }

        public int Brand_id
        {
            get { return brand_id; }
            set { brand_id = value; }
        }

        public ENProduct() { }

        public ENProduct(int id, string name, float price, int category_id, string description, int brand_id) { }

        public bool Create() { }

        public bool Update() { }

        public bool Delete() { }

        public bool Read() { }

        public bool ReadFirst() { }

        public bool ReadNext() { }

        public bool ReadPrev() { }



    }
}
