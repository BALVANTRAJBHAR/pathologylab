using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Configuration;

namespace Pathology
{
    public partial class Registration : Form
    {
        public Registration()
        {
            InitializeComponent();
        }

        string connectionString = ConfigurationManager.ConnectionStrings["PatientDB"].ConnectionString;
        private void Registration_Load(object sender, EventArgs e)
        {
            TXT_USERID.Select();
            LoadUserData();
        }

        private void LoadUserData()
        {
            string query = "SELECT * FROM Users";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    dataGridView1.DataSource = table;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private bool IsValidPhone(string phone)
        {
            string pattern = @"^\d{10,15}$";
            return Regex.IsMatch(phone, pattern);
        }

        private bool IsValidEmail(string email)
        {
            string pattern = @"^[\w\.-]+@[\w\.-]+\.\w{2,4}$";
            return Regex.IsMatch(email, pattern);
        }

        private void RegisterUser()
        {
            if (string.IsNullOrWhiteSpace(TXT_USERID.Text) ||
                string.IsNullOrWhiteSpace(TXT_USERNAME.Text) ||
                string.IsNullOrWhiteSpace(TXT_PASS.Text))
            {
                MessageBox.Show("User ID, Username, and Password are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!string.IsNullOrWhiteSpace(TXT_EMAIL.Text) && !IsValidEmail(TXT_EMAIL.Text))
            {
                MessageBox.Show("Please enter a valid email address.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!string.IsNullOrWhiteSpace(TXT_PHONE.Text) && !IsValidPhone(TXT_PHONE.Text))
            {
                MessageBox.Show("Please enter a valid phone number (10–15 digits).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //string connectionString = "Data Source=DESKTOP-FTTPKUK;Initial Catalog=PATHOLOGY;User ID=sa;Password=balvant@123";
            
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_RegisterUser", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserId", TXT_USERID.Text);
                cmd.Parameters.AddWithValue("@Username", TXT_USERNAME.Text);
                cmd.Parameters.AddWithValue("@Password", Module1.Encrypt(TXT_PASS.Text)); // Implement Encrypt()
                cmd.Parameters.AddWithValue("@Email", TXT_EMAIL.Text);
                cmd.Parameters.AddWithValue("@PhoneNumber", TXT_PHONE.Text);
                cmd.Parameters.AddWithValue("@RoleId", CMB_USERTYPE.Text == "ADMIN" ? 1 : 0);
                cmd.Parameters.AddWithValue("@CreatedBy", Module1.USERS); // Ensure USERS is defined
                cmd.Parameters.AddWithValue("@IsActive", "Y");
                cmd.Parameters.AddWithValue("@Status", 1);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Registration successful.", "REGISTRATION", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

   

        private void BTN_SAVE_Click(object sender, EventArgs e)
        {
            RegisterUser();
            ClearForm();
            TXT_USERID.Focus();
        }

       

        private void ClearForm()
        {
            foreach (Control ctrl in GroupBox1.Controls)
            {
                if (ctrl is TextBox textBox)
                {
                    textBox.Clear();
                }
            }

            TXT_USERID.Focus();
        }


        private void BTN_REFRESH_Click_1(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void BTN_EXIT_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void TXT_USERID_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                TXT_USERNAME.Focus();

        }

        private void TXT_USERNAME_KeyDown_1(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Enter)
                TXT_PASS.Focus();
        }

        private void TXT_PASS_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                CMB_USERTYPE.Focus();

        }

        private void CMB_USERTYPE_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                TXT_EMAIL.Focus();

        }

        private void TXT_EMAIL_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                TXT_PHONE.Focus();
        }

        private void TXT_PHONE_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                BTN_SAVE.Focus();
        }
    }
}
