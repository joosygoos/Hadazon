using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library
{
    public class ENDiscount
    {
        private String code;
        private float percentage;
        public String Code
        {
            get { return code; }
            set { code = value; }
        }
       
        public float Percentage
        {
            get { return percentage; }
            set { percentage = value; }
        }
        public ENDiscount()
        {
        }
        public ENDiscount(string name, float percentage)
        {
        }
    }
    
    
}
