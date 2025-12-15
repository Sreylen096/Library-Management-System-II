using ProjectLibrary.Interface;
using ProjectLibrary.Models;
//using ProjectLibrary.Repositories;
using ProjectLibrary.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace ProjectLibrary.BaseDataLoader
{
    public class DataLoader : IDataLoader
    {
        private readonly DataGridView dgv;
        private readonly BookService bookService;
        private readonly StaffService staffService;
        private readonly UserService userService;
        private readonly InvoiceService invoiceService;
        private readonly ReportService reportService;
        private readonly SupplierService supplierService;
        private readonly MemberService memberService;

        //private readonly MemberRepository memberRepository;

        public DataLoader(DataGridView dgv, BookService bookService, StaffService staffService, MemberService memberService, UserService userService,
                          InvoiceService invoiceService, ReportService reportService, SupplierService supplierService)
        {
            this.dgv = dgv;
            this.bookService = bookService;
            this.staffService = staffService;
            //this.memberRepository = memberRepository;
            this.userService = userService;
            this.invoiceService = invoiceService;
            this.reportService = reportService;
            this.supplierService = supplierService;
            this.memberService = memberService;
        }

        public void LoadData(string viewType, Action<dynamic> editCallback, Action<dynamic> deleteCallback)
        {
            switch (viewType)
            {
                case "Book":
                    dgv.DataSource = bookService.GetAllBooks();
                    SetUpColumns(new Dictionary<string, string>
                {
                    { "bookCode", "លេខកូដ" },
                    { "bookTitle", "ចំណងជើង" },
                    { "genres", "ប្រភេទ" },
                    { "author", "អ្នកនិពន្ធ" }
                });
                    break;
                case "Staff":
                    dgv.DataSource = staffService.GetAllStaff();
                    SetUpColumns(new Dictionary<string, string>
                {
                    { "ID", "លេខសម្គាល់" },
                    { "FullName", "ឈ្មោះបុគ្គលិក" },
                    { "StaffPosition", "តួនាទី" },
                    { "PhoneNumber", "លេខទំនាក់ទំនង" }
                });
                    break;
                // Add cases for each entity type
                case "Member":
                    dgv.DataSource = memberService.GetAllMembers();
                    SetUpColumns(new Dictionary<string, string>
                    {
                        { "ID", "លេខសម្គាល់សមាជីក" },
                        { "FullName", "ឈ្មោះសមាជិក" },
                        { "Gender", "ភេទ" },
                        { "PhoneNumber", "លេខទំនាក់ទំនង" }
                    });
                    break;
                case "Supplier":
                    dgv.DataSource = supplierService.GetAllSuppliers();
                    SetUpColumns(new Dictionary<string, string>
                    {
                        { "SupplierID", "លេខសម្គាល់អ្នកផ្គត់ផ្គង់" },
                        { "SupplierName", "ឈ្មោះអ្នកផ្គត់ផ្គង់" },
                        { "SupplierAddr", "អាសយដ្ឋាន" },
                        { "SupPhone", "លេខទំនាក់ទំនង" }
                    });
                    break;
                case "User":
                    dgv.DataSource = userService.GetAllUsers();
                    SetUpColumns(new Dictionary<string, string>
                    {
                        { "UserID", "លេខសម្គាល់អ្នកប្រើប្រាស់" },
                        { "UserName", "ឈ្មោះអ្នកប្រើប្រាស់" },
                        { "Password", "លេខសម្ងាត់" },
                        { "StaffName", "ឈ្មោះបុគ្គលិក" }
                    });
                    break;
                case "Invoice":
                    dgv.DataSource = invoiceService.GetAllInvoices();
                    SetUpColumns(new Dictionary<string, string>
                    {
                        { "InvoiceNo", "លេខសម្គាល់វិក្កយបត្រ" },
                        { "InvoiceDate", "កាលបរិច្ឋេទ" },
                        { "MemberID", "លេខសម្គាល់សមាជីក" },
                        { "StaffName", "ឈ្មោះបុគ្គលិក" },
                        { "TotalAmount", "តម្លៃសរុប" }
                    });
                    break;
                    // Add additional cases as needed...
            }

            AddEditDeleteButtons(editCallback, deleteCallback);
        }

        public T GetEntityById<T>(object id)
        {
            // Handle case where id is int
            if (id is int intId)
            {
                // Use appropriate service based on T
                if (typeof(T) == typeof(Book)) return (T)(object)bookService.GetBookByCode(intId);
                if (typeof(T) == typeof(Staff)) return (T)(object)staffService.GetStaffById(intId);
                if (typeof(T) == typeof(Member)) return (T)(object)memberService.GetMemberByID(intId);
                if (typeof(T) == typeof(User)) return (T)(object)userService.GetUserByID(intId);
                if (typeof(T) == typeof(Invoice)) return (T)(object)invoiceService.GetInvoiceByNo(intId);
                // Add more cases here as needed for int
            }

            // Handle case where id is byte
            else if (id is byte byteId)
            {
                // Use appropriate service based on T
                if (typeof(T) == typeof(Supplier)) return (T)(object)supplierService.GetSupplierByID(byteId);
                // Add more cases here as needed for byte
            }

            // If neither int nor byte, throw exception
            throw new NotSupportedException($"Unsupported entity type or invalid ID type for {typeof(T).Name} with ID type {id.GetType().Name}");
        }
        public bool DeleteEntityById<T>(object id)
        {
            if (id is int intId)
            {
                // Use appropriate service based on T
                if (typeof(T) == typeof(Book)) return bookService.DeleteBook(intId);
                if (typeof(T) == typeof(Staff)) return staffService.DeleteStaff(intId);
                if (typeof(T) == typeof(Member)) return memberService.DeleteMember(intId);
                if (typeof(T) == typeof(Invoice)) return invoiceService.DeleteInvoice(intId);
                if (typeof(T) == typeof(User)) return userService.DeleteUser(intId);
            }
            else if (id is byte byteId)
            {
                if (typeof(T) == typeof(Supplier)) return supplierService.DeleteSupplier(byteId);
            }

            // Add more cases for other entity types...

            throw new NotSupportedException("Unsupported entity type");
        }

        private void SetUpColumns(Dictionary<string, string> columns)
        {
            dgv.AutoGenerateColumns = false;
            dgv.Columns.Clear();
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.Single;


            foreach (var column in columns)
            {
                var dataColumn = new DataGridViewTextBoxColumn
                {
                    DataPropertyName = column.Key,
                    HeaderText = column.Value,
                    ReadOnly = true,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill // Automatically adjust column width to fit the content
                };

                dataColumn.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
                dataColumn.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

                if (column.Key == "bookCode" || column.Key == "ID")
                {
                    dataColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    dataColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dataColumn.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dataColumn.Width = 100;

                }

                dgv.Columns.Add(dataColumn);
            }
        }
        private void AddEditDeleteButtons(Action<dynamic> editCallback, Action<dynamic> deleteCallback)
        {
            DataGridViewButtonColumn CreateButtonColumn(string headerText, string name) =>
                new DataGridViewButtonColumn
                {
                    HeaderText = headerText,
                    Text = headerText,
                    UseColumnTextForButtonValue = true,
                    Name = name,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                    Width = 100,
                    HeaderCell = { Style = { Alignment = DataGridViewContentAlignment.MiddleCenter } },
                    DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
                };

            dgv.Columns.AddRange(
                CreateButtonColumn("កែប្រែ", "Edit"),
                CreateButtonColumn("លុប", "Delete")
            );

            dgv.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    var column = dgv.Columns[e.ColumnIndex];
                    var idValue = dgv.Rows[e.RowIndex].Cells[0].Value;

                    if (idValue is int idInt)
                    {
                        if (column.Name == "Edit")
                            editCallback(idInt);
                        else if (column.Name == "Delete")
                            deleteCallback(idInt);
                    }
                    else if (idValue is byte idByte)
                    {
                        if (column.Name == "Edit")
                            editCallback(idByte);
                        else if (column.Name == "Delete")
                            deleteCallback(idByte);
                    }
                    else
                    {
                        throw new InvalidCastException($"Unsupported ID type: {idValue.GetType().Name} in DataGridView.");
                    }
                }
            };
        }
    }

}
