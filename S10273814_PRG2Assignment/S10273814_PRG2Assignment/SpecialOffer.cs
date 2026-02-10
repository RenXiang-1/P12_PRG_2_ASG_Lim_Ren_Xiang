using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//========================================================== 
// Student Number : S10273814 
// Student Name : Lim Ren Xiang
// Individual Student
//========================================================== 
namespace S10273814_PRG2Assignment
{
    internal class SpecialOffer
    {
        //create SpecialOffer class properties
        private string offerCode;
        public string OfferCode { get { return offerCode; } set { offerCode = value; } }
        private string offerDesc;
        public string OfferDesc { get { return offerDesc; } set { offerDesc = value; } }
        private double discount;
        public double Discount { get { return discount; } set { discount = value; } }
        //create SpecialOffer class constructor
        public SpecialOffer(string offer_Code, string offer_Desc, double _discount)
        {
            offerCode = offer_Code;
            offerDesc = offer_Desc;
            discount = _discount;
        }
        //ToString
        public override string ToString()
        {
            return $"Offer Code: {offerCode} Offer Description: {offerDesc} Offer Discount: ({discount * 100}% off)";
        }
    }

}
