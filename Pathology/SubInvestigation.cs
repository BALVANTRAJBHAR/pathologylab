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
    public partial class SubInvestigation : Form
    {
        public SubInvestigation()
        {
            InitializeComponent();
        }
        string CONNSTR = ConfigurationManager.ConnectionStrings["PatientDB"].ConnectionString;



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
                        MessageBox.Show("No records found in MasterTest table.", "SUB INVESTIGATION", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                    CMB_MASTERTEST.SelectedIndexChanged += CMB_MASTERTEST_SelectedIndexChanged;

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "SUB INVESTIGATION", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                        MessageBox.Show("No records found in UNITMASTER table.", "SUB INVESTIGATION", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                    //CMB_MASTERTEST.SelectedIndexChanged += CMB_MASTERTEST_SelectedIndexChanged;

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "SUB INVESTIGATION", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        bool CheckExistTest()
        {
            string QUERY = "SELECT * FROM SUBINVESTIGATION WHERE UPPER(SI_NAME) = '" + TXT_SUBINVESTIGATION.Text.Trim().ToUpper() + "'";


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
                            MessageBox.Show("This Sub Investigation Name already exist!", "SUB INVESTIGATION", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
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
                    ((ComboBox)ctrl).SelectedIndex = -1;
                }
            }
        }



        private void BTN_EXIT_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        
        private void CMB_MASTERTEST_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CMB_MASTERTEST.SelectedIndex == -1 || CMB_MASTERTEST.SelectedItem == null)
            {
                //MessageBox.Show("Please select a Master Test", "SUB INVESTIGATION", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            CMB_MASTERTEST.SelectedIndexChanged -= CMB_MASTERTEST_SelectedIndexChanged;
            CMB_MSUBTEST.SelectedIndexChanged -= CMB_MSUBTEST_SelectedIndexChanged;
            LoadMasterSubTest();
            CMB_MSUBTEST.SelectedIndexChanged += CMB_MSUBTEST_SelectedIndexChanged;
            CMB_MASTERTEST.SelectedIndexChanged += CMB_MASTERTEST_SelectedIndexChanged;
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
                        MessageBox.Show("No records found in MASTERSUBTEST table.", "SUB INVESTIGATION", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "SUB INVESTIGATION", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BTN_EXIT_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BTN_REFRESH_Click_1(object sender, EventArgs e)
        {
            Clear_GroupTXTControl();
            Clear_GroupCMBControl();
        }



        private void CMB_MSUBTEST_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CMB_MASTERTEST.SelectedIndex == -1 || CMB_MASTERTEST.SelectedItem == null)
            {
                MessageBox.Show("Please select a Master Test", "SUB INVESTIGATION", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            //CMB_INVESTIGATION.SelectedIndexChanged -= CMB_INVESTIGATION_SelectedIndexChanged;
            LoadINVESTIGATION();
            //CMB_INVESTIGATION.SelectedIndexChanged -= CMB_INVESTIGATION_SelectedIndexChanged;
        }


        private void LoadINVESTIGATION()
        {
            using (SqlConnection conn = new SqlConnection(CONNSTR))
            {
                try
                {
                    conn.Open();

                    string query = "SELECT INV_ID, INV_NAME FROM INVESTIGATION WHERE MT_IDS = " + CMB_MASTERTEST.SelectedValue + " AND MST_IDS = " + CMB_MSUBTEST.SelectedValue + " ";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        CMB_INVESTIGATION.DataSource = dt;
                        CMB_INVESTIGATION.DisplayMember = "INV_NAME";
                        CMB_INVESTIGATION.ValueMember = "INV_ID";
                        CMB_INVESTIGATION.SelectedIndex = -1; // Optional: no selection
                    }
                    else
                    {
                        // Optional: clear ComboBox or show message
                        CMB_MASTERTEST.DataSource = null;
                        MessageBox.Show("No records found in INVESTIGATION table.", "SUB INVESTIGATION", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "SUB INVESTIGATION", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void SubInvestigation_Load(object sender, EventArgs e)
        {
            CMB_MASTERTEST.Select();
            
            LoadMasterTest();
            LoadUNIT();
            LoadSIHHEADER();
            LoadSubInvestigationData();
            TXT_MINVALUE.TextChanged += TXT_MINVALUE_TextChanged;
            TXT_MAXVALUE.TextChanged += TXT_MAXVALUE_TextChanged;
            PlaceHolders();
        }

        private void PlaceHolders()
        {
            // Male
            SetPlaceholder(TXT_MINVALUE, "Male");
            SetPlaceholder(TXT_MAXVALUE, "Male");

            // Female
            SetPlaceholder(TXT_FMINV, "Female");
            SetPlaceholder(TXT_FMAXV, "Female");

            // Child
            SetPlaceholder(TXT_CHMINV, "Child");
            SetPlaceholder(TXT_CHMAXV, "Child");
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
        private void LoadSubInvestigationData()
        {
            string query = "SELECT * FROM SUBINVESTIGATION";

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

        private void LoadSIHHEADER()
        {
            using (SqlConnection conn = new SqlConnection(CONNSTR))
            {
                try
                {
                    //CMB_MASTERTEST.SelectedIndexChanged -= CMB_MASTERTEST_SelectedIndexChanged;

                    conn.Open();
                    string query = "SELECT SIH_ID, SIH_NAME FROM SIHEADER ORDER BY SIH_ID";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        CMB_HEADER.DataSource = dt;
                        CMB_HEADER.DisplayMember = "SIH_NAME";
                        CMB_HEADER.ValueMember = "SIH_ID";
                        CMB_HEADER.SelectedIndex = -1; // Optional: no selection
                    }
                    else
                    {
                        // Optional: clear ComboBox or show message
                        CMB_HEADER.DataSource = null;
                        MessageBox.Show("No records found in SIHEADER table.", "SUB INVESTIGATION", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                    //CMB_MASTERTEST.SelectedIndexChanged += CMB_MASTERTEST_SelectedIndexChanged;

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "SUB INVESTIGATION", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void BTN_SAVE_Click(object sender, EventArgs e)
        {
            try
            {
                if (CMB_MASTERTEST.SelectedIndex == -1 || CMB_MASTERTEST.SelectedItem == null)
                {
                    MessageBox.Show("Please select a Master Test", "SUB INVESTIGATION", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                if (CMB_MSUBTEST.SelectedIndex == -1 || CMB_MSUBTEST.SelectedItem == null)
                {
                    MessageBox.Show("Please select a Master SubTest", "SUB INVESTIGATION", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                if (CMB_HEADER.SelectedIndex == -1 || CMB_HEADER.SelectedItem == null)
                {
                    MessageBox.Show("Please select SI HEADER", "SUB INVESTIGATION", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                if (string.IsNullOrWhiteSpace(TXT_SUBINVESTIGATION.Text))
                {
                    MessageBox.Show("Please Enter SUB Investigation Name", "SUB INVESTIGATION", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

               

                if (CheckExistTest())
                {
                    return;
                }

                string query = "INSERT INTO SUBINVESTIGATION (MT_IDS, MST_IDS, INV_IDS, SI_HEADER , SI_NAME, SI_UNIT, SI_MINVALUE, SI_MAXVALUE, SI_FMINV, SI_FMAXV, SI_CHMINV, SI_CHMAXV, SI_REMARK, SI_CREATED_BY,SI_TYPE) " +
               "VALUES (@MT_IDS, @MST_IDS, @INV_IDS, @SI_HEADER, @SI_NAME, @SI_UNIT, @SI_MINVALUE, @SI_MAXVALUE, @SI_FMINV, @SI_FMAXV, @SI_CHMINV, @SI_CHMAXV, @SI_REMARK, @SI_CREATED_BY, @SI_TYPE)";

                using (SqlConnection con = new SqlConnection(CONNSTR))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {

                        cmd.Parameters.AddWithValue("@MT_IDS", CMB_MASTERTEST.SelectedValue);
                        cmd.Parameters.AddWithValue("@MST_IDS", CMB_MSUBTEST.SelectedValue);
                        cmd.Parameters.AddWithValue("@INV_IDS", CMB_INVESTIGATION.SelectedValue);
                        cmd.Parameters.AddWithValue("@SI_HEADER", CMB_HEADER.Text.Trim());
                        cmd.Parameters.AddWithValue("@SI_NAME", TXT_SUBINVESTIGATION.Text.Trim());
                        cmd.Parameters.AddWithValue("@SI_UNIT", CMB_UNIT.Text.Trim());

                        cmd.Parameters.AddWithValue("@SI_MINVALUE", GetNullableDecimal(TXT_MINVALUE.Text, "Male"));
                        cmd.Parameters.AddWithValue("@SI_MAXVALUE", GetNullableDecimal(TXT_MAXVALUE.Text, "Male"));

                        cmd.Parameters.AddWithValue("@SI_FMINV", GetNullableDecimal(TXT_FMINV.Text, "Female"));
                        cmd.Parameters.AddWithValue("@SI_FMAXV", GetNullableDecimal(TXT_FMAXV.Text, "Female"));

                        cmd.Parameters.AddWithValue("@SI_CHMINV", GetNullableDecimal(TXT_CHMINV.Text, "Child"));
                        cmd.Parameters.AddWithValue("@SI_CHMAXV", GetNullableDecimal(TXT_CHMAXV.Text, "Child"));

                        cmd.Parameters.AddWithValue("@SI_REMARK", TXT_REMARK.Text.Trim());
                        cmd.Parameters.AddWithValue("@SI_CREATED_BY", Module1.USERS);
                        cmd.Parameters.AddWithValue("@SI_TYPE", CMB_SITYPE.Text.Trim());

                        con.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Sub Investigation saved successfully!", "SUB INVESTIGATION", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        CMB_MASTERTEST.SelectedIndexChanged -= CMB_MASTERTEST_SelectedIndexChanged;
                        CMB_MSUBTEST.SelectedIndexChanged -= CMB_MSUBTEST_SelectedIndexChanged;
                        Clear_GroupTXTControl();
                        Clear_GroupCMBControl();
                        CMB_MASTERTEST.SelectedIndexChanged += CMB_MASTERTEST_SelectedIndexChanged;
                        CMB_MSUBTEST.SelectedIndexChanged += CMB_MSUBTEST_SelectedIndexChanged;
                        TXT_SUBINVESTIGATION.Focus();
                    }
                }
                LoadSubInvestigationData();
                PlaceHolders();
                CMB_MSUBTEST.DataSource = null;
                CMB_INVESTIGATION.DataSource = null;
            }
            catch (Exception ex)
            { 
                MessageBox.Show("Error : " + ex.Message, "SUB INVESTIGATION", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private object GetNullableDecimal(string input, string placeholder)
        {
            if (string.IsNullOrWhiteSpace(input) || input.Trim() == placeholder)
                return DBNull.Value;

            return Convert.ToDecimal(input.Trim());
        }

        private void BTN_EXIT_Click_2(object sender, EventArgs e)
        {
            this.Close();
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
                CMB_INVESTIGATION.Focus();
            }
        }

        private void CMB_INVESTIGATION_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                CMB_HEADER.Focus();
            }
        }

        private void CMB_HEADER_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                TXT_SUBINVESTIGATION.Focus();
            }
        }

        private void TXT_SUBINVESTIGATION_KeyDown(object sender, KeyEventArgs e)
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
                CMB_UNIT.Focus();
            }
        }

        private void CMB_UNIT_KeyDown(object sender, KeyEventArgs e)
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

        private void BTN_REFRESH_Click(object sender, EventArgs e)
        {
            CMB_MASTERTEST.SelectedIndexChanged -= CMB_MASTERTEST_SelectedIndexChanged;
            CMB_MSUBTEST.SelectedIndexChanged -= CMB_MSUBTEST_SelectedIndexChanged;
            Clear_GroupTXTControl();
            Clear_GroupCMBControl();
            LoadMasterTest();
            PlaceHolders();
            CMB_MSUBTEST.DataSource = null;
            CMB_INVESTIGATION.DataSource = null;
            CMB_MASTERTEST.SelectedIndexChanged += CMB_MASTERTEST_SelectedIndexChanged;
            CMB_MSUBTEST.SelectedIndexChanged += CMB_MSUBTEST_SelectedIndexChanged;
        }

        private void CMB_SITYPE_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Check if selected text is not null
            string selectedText = CMB_SITYPE.Text;

            // Step-by-step condition
            if (SUB_INV_ANTI.Text == "SUB INV" &&
                !string.IsNullOrWhiteSpace(selectedText) &&
                (selectedText.Contains("+VE -VE") ))
            {
                SUB_INV_ANTI.Text = "ANTIGEN";
            }
            else{ SUB_INV_ANTI.Text = "SUB INV"; }
        }

       
    }
}
