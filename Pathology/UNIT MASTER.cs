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
    public partial class UNIT_MASTER : Form
    {
        public UNIT_MASTER()
        {
            InitializeComponent();
        }
        string CONNSTR = ConfigurationManager.ConnectionStrings["PatientDB"].ConnectionString;

        private void MasterTest_Load(object sender, EventArgs e)
        {
            TXT_UNIT.Select();
        }

      

        bool CheckExistUNIT()
        {
            string QUERY = "SELECT * FROM UNITMASTER WHERE UPPER(UNT_NAME) = '" + TXT_UNIT.Text.Trim().ToUpper() + "'";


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
                            MessageBox.Show("This UNIT Name already exist!", "UNIT MASTER", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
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

        private void TXT_UNIT_KeyDown_1(object sender, KeyEventArgs e)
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

        private void UNIT_MASTER_Load(object sender, EventArgs e)
        {
            TXT_UNIT.Select();
            LoadUnitData();
        }

        private void LoadUnitData()
        {
            string query = "SELECT * FROM UNITMASTER";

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

        private void BTN_SAVE_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(TXT_UNIT.Text))
                {
                    MessageBox.Show("Please Enter UNIT Name", "UNIT MASTER", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                if (CheckExistUNIT())
                {
                    return;
                }

                string Query = "INSERT INTO UNITMASTER(UNT_NAME, UNT_REMARK, UNT_CREATED_BY) VALUES(@UNT_NAME, @UNT_REMARK, @UNT_CREATED_BY)";
                using (SqlConnection con = new SqlConnection(CONNSTR))
                {
                    using (SqlCommand cmd = new SqlCommand(Query, con))
                    {
                        cmd.Parameters.AddWithValue("@UNT_NAME", TXT_UNIT.Text.Trim());
                        cmd.Parameters.AddWithValue("@UNT_REMARK", TXT_REMARK.Text.Trim());
                        cmd.Parameters.AddWithValue("@UNT_CREATED_BY", Module1.USERS);
                        con.Open();
                        cmd.ExecuteNonQuery();
                        //con.Close();
                        MessageBox.Show("UNIT saved successfully!", "UNIT MASTER", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Clear_GroupControl();
                        TXT_UNIT.Focus();
                    }
                }
                LoadUnitData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error : " + ex.Message, "UNIT MASTER", MessageBoxButtons.OK, MessageBoxIcon.Error);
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


        private void BTN_REFRESH_Click_1(object sender, EventArgs e)
        {
            Clear_GroupControl();
            TXT_UNIT.Focus();
            LoadUnitData();
        }

        private void BTN_EXIT_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

       
    }
}
