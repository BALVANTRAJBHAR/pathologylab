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
    public partial class MasterTest : Form
    {
        public MasterTest()
        {
            InitializeComponent();
        }
        string CONNSTR = ConfigurationManager.ConnectionStrings["PatientDB"].ConnectionString;

        private void MasterTest_Load(object sender, EventArgs e)
        {
            TXT_TESTNAME.Select();
            LoadMasterData();
        }

        private void LoadMasterData()
        {
            string query = "SELECT * FROM MASTERTEST";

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

        private void BTN_SAVE_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(TXT_TESTNAME.Text))
                {
                    MessageBox.Show("Please Enter Test Name", "MasterTest", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                if (CheckExistTest())
                {
                    return;
                }

                string Query = "INSERT INTO MASTERTEST(MT_NAME, MT_REMARK, MT_CREATED_BY) VALUES(@MT_NAME, @MT_REMARK, @MT_CREATED_BY)";
                using (SqlConnection con = new SqlConnection(CONNSTR))
                {
                    using (SqlCommand cmd = new SqlCommand(Query, con))
                    {
                        cmd.Parameters.AddWithValue("@MT_NAME", TXT_TESTNAME.Text.Trim());
                        cmd.Parameters.AddWithValue("@MT_REMARK", TXT_REMARK.Text.Trim());
                        cmd.Parameters.AddWithValue("@MT_CREATED_BY", Module1.USERS);
                        con.Open();
                        cmd.ExecuteNonQuery();
                        //con.Close();
                        MessageBox.Show("Test saved successfully!", "MasterTest", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Clear_GrpupControl();
                        TXT_TESTNAME.Focus();
                    }
                }
                LoadMasterData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error : " + ex.Message, "MasterTest", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            
        }


        bool CheckExistTest()
        {
            string QUERY = "SELECT * FROM MASTERTEST WHERE UPPER(MT_NAME) = '" + TXT_TESTNAME.Text.Trim().ToUpper() + "'";
                
                
            using ( SqlConnection CON = new SqlConnection(CONNSTR))
            {
                using (SqlCommand CMD = new SqlCommand(QUERY,CON))
                {
                    CON.Open();
                    using (SqlDataReader READER = CMD.ExecuteReader()) 
                    {
                        //CON.Close();
                        if (READER.Read())
                        {
                            //string TNM = READER["MT_NAME"].ToString();
                            MessageBox.Show("This Test Name already exist!", "MasterTest", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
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

        void Clear_GrpupControl()
        {
            foreach (Control ctrl in groupBox1.Controls)
            {
                if (ctrl is TextBox)
                {
                    ((TextBox)ctrl).Clear();
                }
            }
        }

        private void BTN_REFRESH_Click(object sender, EventArgs e)
        {
            Clear_GrpupControl();
            LoadMasterData();
        }

        private void BTN_EXIT_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void TXT_TESTNAME_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                TXT_REMARK.Focus();
            }
        }

        private void TXT_REMARK_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BTN_SAVE.Focus();
            }
        }
    }
}
