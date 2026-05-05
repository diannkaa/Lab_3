using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba_3
{
    public class Exhibition
    {
        private string title;
        private DateTime startDate;
        private DateTime endDate;

        public string Title
        {
            get { return title; }
            set { title = value; }
        }

        public DateTime StartDate
        {
            get { return startDate; }
            set { startDate = value; }
        }

        public DateTime EndDate
        {
            get { return endDate; }
            set { endDate = value; }
        }
        public Exhibition(string title, DateTime startDate, DateTime endDate)
        {
            this.title = title;
            this.startDate = startDate;
            this.endDate = endDate;
        }
    }
}
