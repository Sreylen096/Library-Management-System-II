using Microsoft.Data.SqlClient;
using ProjectLibrary.BaseDataLoader;
using ProjectLibrary.Services;
using System;
using System.Windows.Forms;

namespace ProjectLibrary.Forms
{
    public partial class FrmBase : Form
    {
        protected DataLoader dataLoader;
        protected void InitializeDataLoader(DataGridView gridView)
        {
            dataLoader = new DataLoader(gridView,
                                        new BookService(),
                                        new StaffService(),
                                        new MemberService(),
                                        //new Repositories.MemberRepository(),
                                        new UserService(),
                                        new InvoiceService(),
                                        new ReportService(),
                                        new SupplierService());
        }
        public FrmBase()
        {
            InitializeComponent();

        }
        public (int TotalInvoices, int TotalSuppliers, int TotalUsers) GetCounts()
        {
            int totalInvoices = 0;
            int totalSuppliers = 0;
            int totalUsers = 0;

            string query = @"SELECT 
                                dbo.fnCountInvoices() AS TotalInvoices, 
                                dbo.fnCountSuppliers() AS TotalSuppliers, 
                                dbo.fnCountUsers() AS TotalUsers";

            using (SqlConnection connection = Helper.Connection)
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        totalInvoices = Convert.ToInt32(reader["TotalInvoices"]);
                        totalSuppliers = Convert.ToInt32(reader["TotalSuppliers"]);
                        totalUsers = Convert.ToInt32(reader["TotalUsers"]);
                    }
                }
            }
            return (totalInvoices, totalSuppliers, totalUsers);
        }
        public (int TotalBooks, int TotalBorrowedBooks, int TotalExpiredBooks) GetBookCounts()
        {
            int totalBooks = 0;
            int totalBorrowedBooks = 0;
            int totalExpiredBooks = 0;

            string query = @"
                            SELECT 
                                TotalBooks, 
                                TotalBorrowedBooks, 
                                TotalExpiredBooks
                            FROM dbo.fnCountBooks();";

            using (SqlConnection connection = Helper.Connection)
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        totalBooks = Convert.ToInt32(reader["TotalBooks"]);
                        totalBorrowedBooks = Convert.ToInt32(reader["TotalBorrowedBooks"]);
                        totalExpiredBooks = Convert.ToInt32(reader["TotalExpiredBooks"]);
                    }
                }
            }

            return (totalBooks, totalBorrowedBooks, totalExpiredBooks);
        }

    }
}
