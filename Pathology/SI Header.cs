using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.Data.SqlClient;

namespace Pathology
{
    public partial class SI_Header : Form
    {
        public SI_Header()
        {
            InitializeComponent();
        }
        string CONNSTR = ConfigurationManager.ConnectionStrings["PatientDB"].ConnectionString;


        private void SI_Header_Load_1(object sender, EventArgs e)
        {
            TXT_HEADER.Select();
            LoadSiHeaderData();
        }

        private void LoadSiHeaderData()
        {
            string query = "SELECT * FROM SIHEADER";

            using (SqlConnection con = new SqlConnection(CONNSTR))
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

        bool CheckExistHEADER()
        {
            string QUERY = "SELECT * FROM SIHEADER WHERE UPPER(SIH_NAME) = '" + TXT_HEADER.Text.Trim().ToUpper() + "'";


            using (SqlConnection CON = new SqlConnection(CONNSTR))
            {
                using (SqlCommand CMD = new SqlCommand(QUERY, CON))
                {
                    CON.Open();
                    using (SqlDataReader READER = CMD.ExecuteReader())
                    {
                        //CON.Close();
                        if (READER.Read())
                        {
                            //string TNM = READER["MT_NAME"].ToString();
                            MessageBox.Show("This Header Name already exist!", "HEADER MASTER", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }

                }
            }
        }



        private void BTN_EXIT_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void TXT_HEADER_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                TXT_REMARK.Focus();
            }
        }

        private void TXT_REMARK_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BTN_SAVE.Focus();
            }
        }




        void Clear_GroupControl()
        {
            foreach (Control ctrl in groupBox1.Controls)
            {
                if (ctrl is TextBox)
                {
                    ((TextBox)ctrl).Clear();
                }
            }
        }

    

        private void BTN_SAVE_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(TXT_HEADER.Text))
                {
                    MessageBox.Show("Please Enter UNIT Name", "UNIT MASTER", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                if (CheckExistHEADER())
                {
                    return;
                }

                string Query = "INSERT INTO SIHEADER(SIH_NAME, SIH_REMARK, SIH_CREATED_BY) VALUES(@SIH_NAME, @SIH_REMARK, @SIH_CREATED_BY)";
                using (SqlConnection con = new SqlConnection(CONNSTR))
                {
                    using (SqlCommand cmd = new SqlCommand(Query, con))
                    {
                        cmd.Parameters.AddWithValue("@SIH_NAME", TXT_HEADER.Text.Trim());
                        cmd.Parameters.AddWithValue("@SIH_REMARK", TXT_REMARK.Text.Trim());
                        cmd.Parameters.AddWithValue("@SIH_CREATED_BY", Module1.USERS);
                        con.Open();
                        cmd.ExecuteNonQuery();
                        //con.Close();
                        MessageBox.Show("SIHEADER saved successfully!", "SI HEADER MASTER", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Clear_GroupControl();
                        TXT_HEADER.Focus();
                    }
                }
                LoadSiHeaderData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error : " + ex.Message, "SI HEADER MASTER", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void BTN_EXIT_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BTN_REFRESH_Click(object sender, EventArgs e)
        {
            Clear_GroupControl();
            LoadSiHeaderData();
        }

        
    }
}
