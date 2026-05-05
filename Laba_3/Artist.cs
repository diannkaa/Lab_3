using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba_3
{
    public class Artist
    {
        private string name;
        private string country;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string Country
        {
            get { return country; }
            set { country = value; }
        }
        public Artist(string name, string country)
        {
            this.name = name;
            this.country = country;
        }
    }
}
