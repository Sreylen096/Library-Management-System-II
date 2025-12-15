using System;
using System.Windows.Forms;

namespace ProjectLibrary.Models
{
    public class Book
    {
        public int BookCode { get; set; }
        public string BookTitle { get; set; }
        public string Genres { get; set; }
        public string Author { get; set; }
        public int PublishYear { get; set; }
        public byte BookQty { get; set; }
        public decimal LateFee { get; set; }
        public decimal Price { get; set; }

        public bool Validate()
        {
            if (PublishYear <= 0)
            {
                MessageBox.Show("Please enter a valid publish year.");
                return false;
            }

            if (BookQty <= 0)
            {
                MessageBox.Show("Quantity must be a valid positive number.");
                return false;
            }

            //if (lateFee <= 0)
            //{
            //    MessageBox.Show("Late fee must be a valid positive number.");
            //    return false;
            //}

            if (Price <= 0)
            {
                MessageBox.Show("Price must be a valid positive number.");
                return false;
            }

            return true;
        }
    }
}
