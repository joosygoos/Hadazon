using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library.EN
{
    public class ENProduct
    {
        private int id;
        private string name;
        private float price;
        private ENCategory category;
        private string description;
        private ENBrand brand;
        private string photoPath;
        private ENSize size;
        private ENSupplier supplier;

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

        public ENCategory Category
        {
            get { return category; }
            set { category = value; }
        }

        public string Description
        {
            get { return description; }
            set { description = value; }
        }

        public ENBrand Brand
        {
            get { return brand; }
            set { brand = value; }
        }

        public string PhotoPath
        {
            get { return photoPath; }
            set { photoPath = value; }

        }

        public ENSize size
        {
            get { return size; }
            set { size = value; }
        }

        public ENSupplier supplier
        {
            get { return supplier}
            set { supplier = value; }
        }

        public ENProduct() { }

        public ENProduct(int id, string name, float price, int category_id, string description, int brand_id) { }

        public bool Create() { }

        public bool Update() { }

        public bool Delete() { }

        public bool Read() { }

    }
}
