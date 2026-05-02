using LibraryCatalog.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryCatalog
{

    public partial class Form1 : Form
    {
        private List<Book> catalog;
        public Form1()
        {
            InitializeComponent();
            catalog = new List<Book>();

            // Add one default book
            catalog.Add(new Book());
            RefreshCatalog();
        }

        private void RefreshCatalog()
        {
            txtDetails.Items.Clear();
            foreach (Book b in catalog)
            {
                txtDetails.Items.Add($"{b.Title} - {b.ISBN}");
            }
        }

        private void lstBooks_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = txtDetails.SelectedIndex;
            if (index >= 0)
            {
                Book selectedBook = catalog[index];
                txtDetailss.Text = selectedBook.GetDetails();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string isbn = txtISBN.Text.Trim();
            string title = txtTitle.Text.Trim();
            string author = txtAuthor.Text.Trim();
            string yearText = txtYear.Text.Trim();
            string copiesText = txtCopies.Text.Trim();

            if (string.IsNullOrEmpty(isbn) || string.IsNullOrEmpty(title) || string.IsNullOrEmpty(author))
            {
                MessageBox.Show("ISBN, Title, and Author are required.");
                return;
            }

            if (string.IsNullOrEmpty(yearText) && string.IsNullOrEmpty(copiesText))
            {
                catalog.Add(new Book(isbn, title, author)); // partial constructor
            }
            else
            {
                if (!int.TryParse(yearText, out int year))
                {
                    MessageBox.Show("Invalid year.");
                    return;
                }
                if (!int.TryParse(copiesText, out int copies))
                {
                    MessageBox.Show("Invalid copies.");
                    return;
                }

                catalog.Add(new Book(isbn, title, author, year, copies)); // full constructor
            }

            RefreshCatalog();
        }

        private void txtDetails_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = txtDetails.SelectedIndex;
            if (index >= 0)
            {
                Book selectedBook = catalog[index];
                txtDetailss.Text = selectedBook.GetDetails();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int index = txtDetails.SelectedIndex; // tama: ListBox ang may SelectedIndex
            if (index >= 0)
            {
                Book selectedBook = catalog[index];
                if (!selectedBook.BorrowCopy())
                {
                    MessageBox.Show("No copies available.");
                }
                txtDetails.Text = selectedBook.GetDetails();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            int index = txtDetails.SelectedIndex;
            if (index >= 0)
            {
                Book selectedBook = catalog[index];
                selectedBook.ReturnCopy();
                txtDetails.Text = selectedBook.GetDetails();
            }
        }

       
        
private void button3_Click(object sender, EventArgs e)
        {
            int index = txtDetails.SelectedIndex;
            if (index >= 0)
            {
                catalog.RemoveAt(index);
                RefreshCatalog();
               
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtISBN.Clear();
            txtTitle.Clear();
            txtAuthor.Clear();
            txtYear.Clear();
            txtCopies.Clear();
            txtISBN.Focus();
        }
    }
    }
    
    
    
    
    
    

    












