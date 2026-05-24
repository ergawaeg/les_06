using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace les_06
{
    public class MethodBook
    {
        private string title;
        private string author;
        private int year;
        private int pages;
        private string publisher = "Просвещение";

        public MethodBook(string title, string author, int year, int pages)
        {
            this.title = title;
            this.author = author;
            this.year = year;
            this.pages = pages;
        }

        public string GetTitle()
        {
            return title;
        }

        public void SetTitle(string value)
        {
            title = value;
        }

        public string GetAuthor()
        {
            return author;
        }

        public int GetYear()
        {
            return year;
        }

        public int GetPages()
        {
            return pages;
        }

        public string GetPublisher()
        {
            return publisher;
        }

        public string GetInformation()
        {
            return $"[Methods] '{title}', {author} ({year} г.), {pages} стр. Изд: {publisher}";
        }
    }
}