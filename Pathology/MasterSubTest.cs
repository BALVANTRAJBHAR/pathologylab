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
    public partial class MasterSubTest : Form
    {
        public MasterSubTest()
        {
            InitializeComponent();
        }
        string CONNSTR = ConfigurationManager.ConnectionStrings["PatientDB"].ConnectionString;

        private void MasterSubTest_Load(object sender, EventArgs e)
        {
            CMB_MASTERTEST.Select();
            LoadMasterTest();
            LoadMasterSubData();
        }

        private void LoadMasterSubData()
        {
            string query = "SELECT * FROM MASTERSUBTEST";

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

        private void LoadMasterTest()
        {
            using (SqlConnection conn = new SqlConnection(CONNSTR))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT MT_ID, MT_NAME FROM MASTERTEST ORDER BY MT_ID";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        CMB_MASTERTEST.DataSource = dt;
                        CMB_MASTERTEST.DisplayMember = "MT_NAME";
                        CMB_MASTERTEST.ValueMember = "MT_ID";
                        CMB_MASTERTEST.SelectedIndex = -1; // Optional: no selection
                    }
                    else
                    {
                        // Optional: clear ComboBox or show message
                        CMB_MASTERTEST.DataSource = null;
                        MessageBox.Show("No records found in MASTERTEST table.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "MasterTest", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void BTN_SAVE_Click(object sender, EventArgs e)
        {
            try
            {
                if (CMB_MASTERTEST.SelectedIndex == -1 || CMB_MASTERTEST.SelectedItem == null)
                {
                    MessageBox.Show("Please select a Master Test", "MasterTest", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                if (string.IsNullOrWhiteSpace(TXT_SUBTESTNAME.Text))
                {
                    MessageBox.Show("Please Enter Test Name", "MasterTest", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                if (CheckExistTest())
                {
                    return;
                }

                string query = "INSERT INTO MASTERSUBTEST (MT_IDS, MST_NAME, MST_REMARK, MST_CREATED_BY) " +
               "VALUES (@MT_IDS, @MST_NAME, @MST_REMARK, @MST_CREATED_BY)";

                using (SqlConnection con = new SqlConnection(CONNSTR))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        // Validate selection first
                        if (CMB_MASTERTEST.SelectedIndex == -1 || CMB_MASTERTEST.SelectedItem == null)
                        {
                            MessageBox.Show("Please select a Master Test", "MasterSubTest", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            return;
                        }

                        cmd.Parameters.AddWithValue("@MT_IDS", CMB_MASTERTEST.SelectedValue);
                        cmd.Parameters.AddWithValue("@MST_NAME", TXT_SUBTESTNAME.Text.Trim());
                        cmd.Parameters.AddWithValue("@MST_REMARK", TXT_REMARK.Text.Trim());
                        cmd.Parameters.AddWithValue("@MST_CREATED_BY", Module1.USERS);

                        con.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("SubTest saved successfully!", "MasterSubTest", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Clear_GroupControl();
                        TXT_SUBTESTNAME.Focus();
                    }
                }
                LoadMasterSubData();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error : " + ex.Message, "MasterTest", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }


        bool CheckExistTest()
        {
            string QUERY = "SELECT * FROM MASTERTEST WHERE UPPER(MT_NAME) = '" + TXT_SUBTESTNAME.Text.Trim().ToUpper() + "'";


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

        private void BTN_REFRESH_Click(object sender, EventArgs e)
        {
            Clear_GroupControl();
            LoadMasterSubData();
        }

        private void BTN_EXIT_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CMB_MASTERTEST_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                TXT_SUBTESTNAME.Focus();
            }
        }

        private void TXT_SUBTESTNAME_KeyDown(object sender, KeyEventArgs e)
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
