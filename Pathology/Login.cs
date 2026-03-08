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
using System.Diagnostics;
using System.Configuration;

namespace Pathology
{
    public partial class Login : Form
    {
        //string connectionString = "Data Source=DESKTOP-FTTPKUK;Initial Catalog=PATHOLOGY;User ID=sa;Password=balvant@123";
        string connectionString = ConfigurationManager.ConnectionStrings["PatientDB"].ConnectionString;
        public Login()
        {
            InitializeComponent();
        }

        private void Login_Load(object sender, EventArgs e)
        {
            //string outputPath = Application.StartupPath + "D:\BALVANT\WINDOW APPLICATION\Pathology\Pathology\bin\Debug\PatientReport\38_13092025.pdf";
            //Module1.GeneratePatientReportOrgnl(Convert.ToInt32(38), connectionString, outputPath);

            LBL_Developer.Text = "";
            TXT_USERID.Select();
        }

     

        private void LoginUser()
        {

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_LoginUser", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserId", TXT_USERID.Text.Trim());
                cmd.Parameters.AddWithValue("@Password", Module1.Encrypt(TXT_PASSWORD.Text.Trim())); // Implement Encrypt()

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int roleId = Convert.ToInt32(reader["RoleId"]);
                        Module1.USERS = (reader["Username"].ToString());
                        if (roleId == 1)
                        {
                            MDIParent1 adminForm = new MDIParent1();
                            adminForm.Show();
                        }
                        else
                        {
                            MDIParent2 userForm = new MDIParent2();
                            userForm.Show();
                        }

                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        TXT_USERID.Focus();
                    }
                }
            }
        }

        private void BTN_CLOSE_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void TXT_USERID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                TXT_PASSWORD.Focus();
            }
        }

        private void TXT_PASSWORD_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BTN_LOGIN.Focus();
            }
        }

        private void LinkLabel1_MouseHover(object sender, EventArgs e)
        {
            LBL_Developer.Text = "Developed by Balvant Rajbhar";
        }

        private void LinkLabel1_MouseLeave(object sender, EventArgs e)
        {
            LBL_Developer.Text = "";
        }

        private void LinkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string url = "https://www.trsforms.com/";
            try
            {
                Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening URL: " + ex.Message);
            }
        }

        private void BTN_LOGIN_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TXT_USERID.Text) || string.IsNullOrWhiteSpace(TXT_PASSWORD.Text))
            {
                MessageBox.Show("Please enter both Userid and Password.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TXT_USERID.Focus();
                return;
            }
            
           LoginUser();
        }

        private void TXT_USERID_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                TXT_PASSWORD.Focus();
            TXT_PASSWORD.SelectAll();
        }

        private void TXT_PASSWORD_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                BTN_LOGIN.Focus();
        }

        private void BTN_CLOSE_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void LinkLabel1_MouseHover_1(object sender, EventArgs e)
        {
            LBL_Developer.Text = "Developed By Balvant Rajbhar";
        }

        private void LinkLabel1_MouseLeave_1(object sender, EventArgs e)
        {
            LBL_Developer.Text = "";
        }
    }
}
