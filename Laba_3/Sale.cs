using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba_3
{
    public class Sale
    {
        private Exhibit exhibit;
        private string buyer;
        private DateTime date;
        private decimal salePrice;
        public string ExhibitName
        {
            get { return exhibit.Name; }
        }
        public Exhibit Exhibit
        {
            get { return exhibit; }
            set { exhibit = value; }
        }

        public string Buyer
        {
            get { return buyer; }
            set { buyer = value; }
        }

        public DateTime Date
        {
            get { return date; }
            set { date = value; }
        }
        public decimal SalePrice
        {
            get { return salePrice; }
            set { salePrice = value; }
        }
        public Sale(Exhibit exhibit, string buyer, DateTime date, decimal salePrice)
        {
            this.exhibit = exhibit;
            this.buyer = buyer;
            this.date = date;
            this.salePrice = salePrice;
        }
    }
}
