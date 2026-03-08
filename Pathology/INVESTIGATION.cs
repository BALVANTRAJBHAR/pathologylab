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
    public partial class INVESTIGATION : Form
    {
        public INVESTIGATION()
        {
            InitializeComponent();
        }
        string CONNSTR = ConfigurationManager.ConnectionStrings["PatientDB"].ConnectionString;

        private void INVESTIGATION_Load(object sender, EventArgs e)
        {
            CMB_MASTERTEST.Select();
            //RDBTN_MALE.Checked = true;
            LoadMasterTest();
            LoadUNIT();
            LoadInvestigationData();

            TXT_MINVALUE.TextChanged += TXT_MINVALUE_TextChanged;
            TXT_MAXVALUE.TextChanged += TXT_MAXVALUE_TextChanged;
            PlaceHolders();
        }

        private void PlaceHolders()
        {
            // Male
            SetPlaceholder(TXT_MINVALUE, "Male Min Value");
            SetPlaceholder(TXT_MAXVALUE, "Male Max Value");

            // Female
            SetPlaceholder(TXT_FMINV, "Female Min Value");
            SetPlaceholder(TXT_FMAXV, "Female Max Value");

            // Child
            SetPlaceholder(TXT_CHMINV, "Child Min Value");
            SetPlaceholder(TXT_CHMAXV, "Child Max Value");
        }

        private void LoadInvestigationData()
        {
            string query = "SELECT * FROM INVESTIGATION";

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
                    CMB_MASTERTEST.SelectedIndexChanged -= CMB_MASTERTEST_SelectedIndexChanged;

                    conn.Open();
                    string query = "SELECT MT_ID, MT_NAME FROM MasterTest ORDER BY MT_ID";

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
                        MessageBox.Show("No records found in MasterTest table.", "INVESTIGATION", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                    CMB_MASTERTEST.SelectedIndexChanged += CMB_MASTERTEST_SelectedIndexChanged;

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "INVESTIGATION", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoadUNIT()
        {
            using (SqlConnection conn = new SqlConnection(CONNSTR))
            {
                try
                {
                    //CMB_MASTERTEST.SelectedIndexChanged -= CMB_MASTERTEST_SelectedIndexChanged;

                    conn.Open();
                    string query = "SELECT UNT_ID, UNT_NAME FROM UNITMASTER ORDER BY UNT_ID";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        CMB_UNIT.DataSource = dt;
                        CMB_UNIT.DisplayMember = "UNT_NAME";
                        CMB_UNIT.ValueMember = "UNT_ID";
                        CMB_UNIT.SelectedIndex = -1; // Optional: no selection
                    }
                    else
                    {
                        // Optional: clear ComboBox or show message
                        CMB_UNIT.DataSource = null;
                        MessageBox.Show("No records found in UNITMASTER table.", "INVESTIGATION", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                    //CMB_MASTERTEST.SelectedIndexChanged += CMB_MASTERTEST_SelectedIndexChanged;

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "INVESTIGATION", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void SetPlaceholder(TextBox textbox, string placeholder)
        {
            textbox.ForeColor = Color.Gray;
            textbox.Text = placeholder;
            textbox.Font = new Font(textbox.Font.FontFamily, 10, FontStyle.Regular);

            textbox.GotFocus += (sender, e) =>
            {
                if (textbox.Text == placeholder)
                {
                    textbox.Text = "";
                    textbox.ForeColor = Color.Black;
                    textbox.Font = new Font(textbox.Font.FontFamily, 10, FontStyle.Regular);
                }
            };

            textbox.LostFocus += (sender, e) =>
            {
                if (string.IsNullOrWhiteSpace(textbox.Text))
                {
                    textbox.Text = placeholder;
                    textbox.ForeColor = Color.Gray;
                    textbox.Font = new Font(textbox.Font.FontFamily, 10, FontStyle.Regular);
                }
            };
        }

        private void TXT_MINVALUE_TextChanged(object sender, EventArgs e)
        {
            // Avoid copying placeholder
            if (TXT_MINVALUE.ForeColor == Color.Gray) return;

           
            TXT_FMINV.Text = TXT_MINVALUE.Text;
            TXT_CHMINV.Text = TXT_MINVALUE.Text;
        }

        private void TXT_MAXVALUE_TextChanged(object sender, EventArgs e)
        {
            // Avoid copying placeholder
            if (TXT_MAXVALUE.ForeColor == Color.Gray) return;

            TXT_FMAXV.Text = TXT_MAXVALUE.Text;
            TXT_CHMAXV.Text = TXT_MAXVALUE.Text;
        }

        bool CheckExistTest()
        {
            string QUERY = "SELECT * FROM INVESTIGATION WHERE UPPER(INV_NAME) = '" + TXT_INVESTIGATION.Text.Trim().ToUpper() + "'";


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

        void Clear_GroupTXTControl()
        {
            foreach (Control ctrl in groupBox1.Controls)
            {
                if (ctrl is TextBox)
                {
                    ((TextBox)ctrl).Clear();
                }
            }
        }

        void Clear_GroupCMBControl()
        {
            foreach (Control ctrl in groupBox1.Controls)
            {
                if (ctrl is ComboBox)
                {
                    ((ComboBox)ctrl).SelectedIndex=-1;
                }
            }
        }

        private void BTN_EXIT_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CMB_MASTERTEST_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                TXT_INVESTIGATION.Focus();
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

        private void CMB_MASTERTEST_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CMB_MASTERTEST.SelectedIndex == -1 || CMB_MASTERTEST.SelectedItem == null)
            {
                MessageBox.Show("Please select a Master SubTest", "INVESTIGATION", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            LoadMasterSubTest();
        }

        private void LoadMasterSubTest()
        {
            using (SqlConnection conn = new SqlConnection(CONNSTR))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT MST_ID, MST_NAME FROM MASTERSUBTEST WHERE MT_IDS = " + CMB_MASTERTEST.SelectedValue + " ";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        CMB_MSUBTEST.DataSource = dt;
                        CMB_MSUBTEST.DisplayMember = "MST_NAME";
                        CMB_MSUBTEST.ValueMember = "MST_ID";
                        CMB_MSUBTEST.SelectedIndex = -1; // Optional: no selection
                    }
                    else
                    {
                        // Optional: clear ComboBox or show message
                        CMB_MSUBTEST.DataSource = null;
                        MessageBox.Show("No records found in MASTERSUBTEST table.", "INVESTIGATION", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "INVESTIGATION", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BTN_EXIT_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BTN_REFRESH_Click_1(object sender, EventArgs e)
        {
            CMB_MASTERTEST.SelectedIndexChanged -= CMB_MASTERTEST_SelectedIndexChanged;
            Clear_GroupTXTControl();
            Clear_GroupCMBControl();
            LoadInvestigationData();
            PlaceHolders();
            CMB_MSUBTEST.DataSource = null;
            CMB_MASTERTEST.SelectedIndexChanged += CMB_MASTERTEST_SelectedIndexChanged;
        }

        private void BTN_SAVE_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (CMB_MASTERTEST.SelectedIndex == -1 || CMB_MASTERTEST.SelectedItem == null)
                {
                    MessageBox.Show("Please select a Master Test", "INVESTIGATION", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                if (CMB_MSUBTEST.SelectedIndex == -1 || CMB_MSUBTEST.SelectedItem == null)
                {
                    MessageBox.Show("Please select a Master SubTest", "INVESTIGATION", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                if (string.IsNullOrWhiteSpace(TXT_INVESTIGATION.Text))
                {
                    MessageBox.Show("Please Enter Investigation Name", "INVESTIGATION", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                if (CheckExistTest())
                {
                    return;
                }

                string query = "INSERT INTO INVESTIGATION (MT_IDS, MST_IDS, INV_NAME, INV_UNIT, INV_MINVALUE, INV_MAXVALUE, INV_FMINV, INV_FMAXV, INV_CHMINV, INV_CHMAXV, INV_REMARK, INV_CREATED_BY) " +
               "VALUES (@MT_IDS, @MST_IDS, @INV_NAME, @INV_UNIT, @INV_MINVALUE, @INV_MAXVALUE, @INV_FMINV, @INV_FMAXV, @INV_CHMINV, @INV_CHMAXV, @INV_REMARK, @INV_CREATED_BY)";

                using (SqlConnection con = new SqlConnection(CONNSTR))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                      
                        cmd.Parameters.AddWithValue("@MT_IDS", CMB_MASTERTEST.SelectedValue);
                        cmd.Parameters.AddWithValue("@MST_IDS", CMB_MSUBTEST.SelectedValue);
                        cmd.Parameters.AddWithValue("@INV_NAME", TXT_INVESTIGATION.Text.Trim());
                        cmd.Parameters.AddWithValue("@INV_UNIT", CMB_UNIT.Text.Trim());

                        cmd.Parameters.AddWithValue("@INV_MINVALUE", GetNullableDecimal(TXT_MINVALUE.Text, "Male Min Value"));
                        cmd.Parameters.AddWithValue("@INV_MAXVALUE", GetNullableDecimal(TXT_MAXVALUE.Text, "Male Max Value"));

                        cmd.Parameters.AddWithValue("@INV_FMINV", GetNullableDecimal(TXT_FMINV.Text, "Female Min Value"));
                        cmd.Parameters.AddWithValue("@INV_FMAXV", GetNullableDecimal(TXT_FMAXV.Text, "Female Max Value"));

                        cmd.Parameters.AddWithValue("@INV_CHMINV", GetNullableDecimal(TXT_CHMINV.Text, "Child Min Value"));
                        cmd.Parameters.AddWithValue("@INV_CHMAXV", GetNullableDecimal(TXT_CHMAXV.Text, "Child Max Value"));

                        cmd.Parameters.AddWithValue("@INV_REMARK", TXT_REMARK.Text.Trim());
                        cmd.Parameters.AddWithValue("@INV_CREATED_BY", Module1.USERS);

                        con.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Investigation saved successfully!", "INVESTIGATION", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        CMB_MASTERTEST.SelectedIndexChanged -= CMB_MASTERTEST_SelectedIndexChanged;
                        Clear_GroupTXTControl();
                        Clear_GroupCMBControl();
                        CMB_MASTERTEST.SelectedIndexChanged += CMB_MASTERTEST_SelectedIndexChanged;
                       
                        TXT_INVESTIGATION.Focus();
                    }
                }
                LoadInvestigationData();
                PlaceHolders();
                CMB_MSUBTEST.DataSource = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error : " + ex.Message, "INVESTIGATION", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private object GetNullableDecimal(string input, string placeholder)
        {
            if (string.IsNullOrWhiteSpace(input) || input.Trim() == placeholder)
                return DBNull.Value;

            return Convert.ToDecimal(input.Trim());
        }



        private void CMB_MASTERTEST_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                CMB_MSUBTEST.Focus();
            }
        }

        private void CMB_MSUBTEST_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                TXT_INVESTIGATION.Focus();
            }
        }

        private void TXT_INVESTIGATION_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                CMB_UNIT.Focus();
            }
        }

        private void CMB_UNIT_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                TXT_MINVALUE.Focus();
            }
        }

        private void TXT_MINVALUE_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                TXT_MAXVALUE.Focus();
            }
        }

        private void TXT_MAXVALUE_KeyDown(object sender, KeyEventArgs e)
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

       
    }
}
