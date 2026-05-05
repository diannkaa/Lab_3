using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Laba_3;

namespace Laba_3
{
    public class Exhibit
    {
        private string name;
        private Artist artist;
        private int year;
        private string technique;
        private decimal price;
        private string status;
        private Exhibition exhibition;


        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public string ArtistName
        {
            get { return artist.Name; }
        }
        public Artist Artist
        {
            get { return artist; }
            set { artist = value; }
        }

        public int Year
        {
            get { return year; }
            set { year = value; }
        }

        public string Technique
        {
            get { return technique; }
            set { technique = value; }
        }

        public decimal Price
        {
            get { return price; }
            set { price = value; }
        }
        public string Status
        {
            get { return status; }
            set { status = value; }
        }

        public string ExhibitionTitle
        {
            get { return exhibition.Title; }
        }
        public Exhibition Exhibition
        {
            get { return exhibition; }
            set { exhibition = value; }
        }

        public Exhibit(string name, Artist artist, int year, string technique, decimal price, string status, Exhibition exhibition)
        {
            this.name = name;
            this.artist = artist;
            this.year = year;
            this.technique = technique;
            this.price = price;
            this.status = status;
            this.exhibition = exhibition;
        }

    }

}
