using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.UI.WinForms;
using Guna.UI2.WinForms;
using Microsoft.Data.SqlClient;
using ProjectLibrary.Forms.Login;
using ProjectLibrary.Models;

namespace ProjectLibrary
{
    public static class Helper
    {
        public static SqlConnection Connection => DatabaseConnection.GetConnection();
        public static void HandleException(Exception ex)
        {
            MessageBox.Show("An error occurred: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        public static bool ValidateTextBoxes(params BunifuTextBox[] textboxes)
        {
            foreach (var textbox in textboxes)
            {
                if (string.IsNullOrWhiteSpace(textbox.Text))
                {
                    MessageBox.Show($"{textbox.Tag} cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textbox.Focus();
                    return false;
                }
            }
            return true;
        }
        public static void ClearControls(this Control control)
        {
            foreach (Control childControl in control.Controls)
            {
                ClearControls(childControl);
            }
            if (control is TextBox textBox)
            {
                if (textBox.Tag?.ToString() != "search")
                {
                    textBox.Clear();
                }
            }
            else if (control.GetType().Name == "Guna2TextBox" || control.GetType().Name == "BunifuTextBox")
            {
                // Check if Tag is not "search" (similar to TextBox)
                if (control.Tag?.ToString() != "search")
                {
                    control.Text = string.Empty; // Clear text for third-party text boxes
                }
            }
            else if (control is ComboBox)
            {
                ((ComboBox)control).SelectedIndex = -1;
                ((ComboBox)control).Text = "";
            }
            else if (control is CheckBox)
            {
                ((CheckBox)control).Checked = false;
            }
        }
        public static void AttachNavigationEvents(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (!(control is DataGridView || control is ListBox || control is DateTimePicker))
                {
                    control.KeyDown += Control_KeyDown;
                    if (control.HasChildren)
                    {
                        AttachNavigationEvents(control);
                    }
                }
            }
        }
        public static void Control_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Down)
            {
                e.SuppressKeyPress = true;
                MoveFocusToNextControl((Control)sender);
            }
            else if (e.KeyCode == Keys.Up)
            {
                e.SuppressKeyPress = true;
                MoveFocusToPreviousControl((Control)sender);
            }
        }
        public static void AttachClickEvents(Dictionary<Control, Type> formMapping)
        {
            foreach (var entry in formMapping)
            {
                entry.Key.Click += (sender, e) => Generic_Click(sender, e, formMapping);
            }
        }
        private static void Generic_Click(object sender, EventArgs e, Dictionary<Control, Type> formMapping)
        {
            if (sender is Control control && formMapping.TryGetValue(control, out Type formType))
            {
                control.BackColor = Color.LightGray;
                Form formInstance = (Form)Activator.CreateInstance(formType);
                formInstance.ShowDialog();
            }
            else
            {
                MessageBox.Show("Control or FormType not found.", "ALERT", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private static void MoveFocusToNextControl(Control currentControl)
        {
            currentControl.FindForm()?.SelectNextControl(currentControl, true, true, true, true);
        }
        private static void MoveFocusToPreviousControl(Control currentControl)
        {
            currentControl.FindForm()?.SelectNextControl(currentControl, false, true, true, true);
        }
        public static void SelectPhoto(OpenFileDialog photoFile, PictureBox image)
        {
            DialogResult result;
            result = photoFile.ShowDialog();

            if (result == DialogResult.OK)
            {
                image.Image = Image.FromFile(photoFile.FileName);
            }
        }
        public static bool IsBookAlreadyInDetails(int bookCode, DataTable dataTable)
        {
            if (dataTable == null)
            {
                return false;
            }
            foreach (DataRow row in dataTable.Rows)
            {
                if (row.Field<int>("BookCode") == bookCode)
                {
                    return true;
                }
            }
            return false;
        }
        public static DataTable Search(string query, string var, object searchValue)
        {
            DataTable resultTable = new DataTable();
            try
            {
                using (SqlCommand cmd = new SqlCommand(query, Connection))
                {
                    cmd.Parameters.AddWithValue(var, searchValue);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    adapter.Fill(resultTable);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return resultTable;
        }
        public static void LoadAddressComboBox(ComboBox cmb, string query, string Code, string Name)
        {
            try
            {
                using (SqlCommand command = new SqlCommand(query, Connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = Convert.ToInt32(reader[Code]);
                        string name = reader[Name].ToString();
                        cmb.Items.Add(new ComboBoxItem(id, name));
                    }
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }
        public static void LoadProvinceComboBox(ComboBox cmb)
        {
            cmb.Items.Clear();
            string query = "SELECT * FROM vGetProvinceName";
            LoadAddressComboBox(cmb, query, "ProvinceCode", "ProvinceName");
        }
        public static void LoadDistrictComboBox(int provinceID, ComboBox cmb)
        {
            string query = $"SELECT * FROM vDistrictNameByProvinceID WHERE ProvinceCode = {provinceID}";
            LoadAddressComboBox(cmb, query, "DistrictCode", "DistrictName");
        }
        public static void LoadCommuneComboBox(int districtID, ComboBox cmb)
        {
            string query = $"SELECT * FROM vCommuneNameByDistrictID WHERE DistrictCode = {districtID}";
            LoadAddressComboBox(cmb, query, "CommuneCode", "CommuneName");
        }
        public static bool MemberHasBook(int memberId, int bookCode)
        {
            string query = @"SELECT dbo.fnMemberHasBook(@MemberID, @BookCode)";
            using (SqlCommand command = new SqlCommand(query, Connection))
            {
                command.CommandType = CommandType.Text;

                command.Parameters.AddWithValue("@MemberID", memberId);
                command.Parameters.AddWithValue("@BookCode", bookCode);

                var result = command.ExecuteScalar();
                return result != null && (bool)result;
            }
        }
        public static void LoadCombobox(string query, string disMember, string valMember, ComboBox cmb)
        {
            using (SqlDataAdapter dataAdapter = new SqlDataAdapter(query, Connection))
            {
                DataTable dataTable = new DataTable();
                dataAdapter.Fill(dataTable);

                cmb.Tag = dataTable.Copy();
                cmb.DisplayMember = disMember;
                cmb.ValueMember = valMember;
                cmb.DataSource = dataTable;
            }
        }
        public static bool ValidateAndFetchMemberData(ComboBox cmb, Guna2TextBox txt, out DataTable resultTable)
        {
            bool isValidate = false;
            resultTable = new DataTable();
            if (!string.IsNullOrEmpty(cmb.Text))
            {
                int selectedMemberID;
                if (int.TryParse(cmb.Text, out selectedMemberID))
                {
                    // Assuming cmbMemberID is bound to a DataTable or DataView.
                    DataTable dataSource = (cmb.DataSource as DataView)?.Table ?? cmb.DataSource as DataTable;
                    if (dataSource != null)
                    {
                        DataRow[] foundRows = dataSource.Select("MemberID = " + selectedMemberID);
                        if (foundRows.Length > 0)
                        {
                            DataRow selectedRow = foundRows[0];
                            string memberName = selectedRow["MemberName"].ToString();
                            txt.Text = memberName;
                            string query = "SELECT * FROM fnGetBorrowByMemberID(@MemberID)";

                            // Fetching results based on the selected MemberID.
                            resultTable = Search(query, "@MemberID", selectedMemberID);
                            isValidate = true;
                        }
                        else
                        {
                            isValidate = false;
                            MessageBox.Show("No member found with the entered MemberID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                else
                {
                    isValidate = false;
                    MessageBox.Show("Invalid Member ID entered.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txt.Text = "";
                }
            }
            return isValidate;
        }
        public static bool ValidateAndFetchData(ComboBox cmb, Guna2TextBox txt, string cmbVal, string txtVal)
        {
            bool isValidate = false;
            if (!string.IsNullOrEmpty(cmb.Text))
            {
                int selectedMemberID;
                if (int.TryParse(cmb.Text, out selectedMemberID))
                {
                    DataTable dataSource = (cmb.DataSource as DataView)?.Table ?? cmb.DataSource as DataTable;
                    if (dataSource != null)
                    {
                        DataRow[] foundRows = dataSource.Select($"{cmbVal} = " + selectedMemberID);
                        if (foundRows.Length > 0)
                        {
                            DataRow selectedRow = foundRows[0];
                            string memberName = selectedRow[txtVal].ToString();
                            txt.Text = memberName;
                            isValidate = true;
                        }
                        else
                        {
                            MessageBox.Show($"No {cmbVal} found with the entered {cmb.Text} . Please Insert correct {cmbVal}.");
                            txt.Text = "";
                            isValidate = false;
                        }
                    }
                }
                else
                {
                    MessageBox.Show($"Invalid {cmbVal} entered.");
                    txt.Text = "";
                    isValidate = false;
                }
            }
            return isValidate;
        }
        public static void ShowInCombobox(DataTable resultTable, ComboBox cmb, string item)
        {
            if (resultTable != null)
            {
                if (resultTable.Columns.Contains(item))
                {
                    cmb.DisplayMember = item;
                    cmb.ValueMember = item;
                    cmb.DataSource = resultTable;
                }
                else
                {
                    MessageBox.Show($"The column {item} was not found in the result set.", "Column Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public static void ShowMessage(string message, string caption, Control focusControl = null)
        {
            MessageBox.Show(message, caption, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            focusControl?.Focus();
        }

        public static void ShowError(string message, string caption)
        {
            MessageBox.Show(message, caption, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void ShowSuccess(string message, string caption)
        {
            MessageBox.Show(message, caption, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        public static void PerformLogin()
        {
            using (FormLogin loginForm = new FormLogin())
            {
                loginForm.ShowDialog();
                if (loginForm.DialogResult != DialogResult.OK)
                {
                    Application.Exit();
                }
                //else
                //{
                //    fMain.Show();
                //}
            }
        }

        // Get Authors for aid on Search book by author name
        public static List<string> GetAllAuthorNames()
        {
            List<string> authors = new List<string>();

            try
            {
                string query = "SELECT Author FROM fnGetAllAuthorNames();";
                using (SqlCommand cmd = new SqlCommand(query, Connection))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            authors.Add(reader["Author"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return authors;
        }

    }
}

