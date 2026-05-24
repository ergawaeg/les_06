using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace les_06
{
    public class FeaturesBook
    {
        public string Title { get { return Title; } set { Title = value; } }
        public string Author { get { return Author; } }

        public int Year { get; set; }
        public int Pages { get; set; }

        public string Publisher { get; set; } = "Наука";

        public string Information()
        {
            return $"[Features] '{Title}', {Author} ({Year} г.), {Pages} стр. Изд: {Publisher}";
        }

        public FeaturesBook(string title, string author, int year, int pages)
        {
            Title = title;
            Year = year;
            Pages = pages;
        }
    }
}