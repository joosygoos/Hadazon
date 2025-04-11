using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace library
{
    internal class ENReceipt
    {
        private int code;

        private float price;

        private List<ENProduct> products;


        public int Code
        {
            get { return code; }
            set { code = value; }
        }




        public float Price
        {
            get { return price; }
            set { price = value; }
        }



        public List<ENProduct> Products
        {
            get { return products; }
            set { products = value; }
        }


        public ENReceipt()
        {
        }
        public ENReceipt(int code, float price, List<ENProduct> products){}


        public bool Create()
        {
       
        }

        public bool Update()
        {
     
        }

        public bool Delete()
        {
         
        }

        public bool Read()
        {
          
        }

        public bool ReadFirst()
        {
            
        }


        public bool ReadNext()
        {
      
        }


        public bool ReadPrev()
        {
           
        }

        public bool ReadAll()
        {
         
        }


        public bool ReadByCode()
        {
           
        }

    

        public bool ReadByDate()
        {
            
        }






    }
}
