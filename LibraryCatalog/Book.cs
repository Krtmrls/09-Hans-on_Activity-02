using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryCatalog.Models;


namespace LibraryCatalog.Models
{
    public class Book
    {
        // Private fields
        private string _isbn;
        private string _title;
        private string _author;
        private int _year;
        private int _copies;

        // Properties with validation
        public string ISBN
        {
            get { return _isbn; }
            set { _isbn = value; }
        }

        public string Title
        {
            get { return _title; }
            set { _title = value; }
        }

        public string Author
        {
            get { return _author; }
            set { _author = value; }
        }

        public int Year
        {
            get { return _year; }
            set
            {
                int currentYear = DateTime.Now.Year;
                if (value < 1450 || value > currentYear)
                    _year = 1450;
                else
                    _year = value;
            }
        }

        public int Copies
        {
            get { return _copies; }
            set
            {
                if (value < 0)
                    _copies = 0;
                else
                    _copies = value;
            }
        }

        // Default constructor
        public Book()
        {
            ISBN = "000-0000000000";
            Title = "Untitled";
            Author = "Unknown";
            Year = 1450;
            Copies = 0;
        }

        // Partial constructor (ISBN, Title, Author only)
        public Book(string isbn, string title, string author)
        {
            ISBN = isbn;
            Title = title;
            Author = author;
            Year = 1450;
            Copies = 0;
        }

        // Full constructor (all fields)
        public Book(string isbn, string title, string author, int year, int copies)
        {
            ISBN = isbn;
            Title = title;
            Author = author;
            Year = year;     // goes through validation
            Copies = copies; // goes through validation
        }

        // Methods
        public string GetDetails()
        {
            return $"ISBN: {ISBN}\nTitle: {Title}\nAuthor: {Author}\nYear: {Year}\nCopies: {Copies}";
        }

        public bool BorrowCopy()
        {
            if (Copies > 0)
            {
                Copies--;
                return true;
            }
            return false;
        }

        public bool ReturnCopy()
        {
            Copies++;
            return true;
        }
    }
}

