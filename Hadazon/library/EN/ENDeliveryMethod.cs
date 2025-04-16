namespace library.EN
{
    public class ENDeliveryMethod
    {
        private int id;
        private string name;
        private float price;
        private float freePrice;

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
        public float FreePrice
        {
            get { return freePrice; }
            set { freePrice = value; }
        }

        public ENDeliveryMethod()
        {
        }

        public ENDeliveryMethod(int id, string name, float price, float freePrice)
        {
            this.id = id;
            this.name = name;
            this.price = price;
            this.freePrice = freePrice;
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
    }
}
