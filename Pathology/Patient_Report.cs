using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pathology
{
    public partial class Patient_Report : Form
    {
        public Patient_Report()
        {
            InitializeComponent();
        }

        private class LoadingForm : Form
        {
            public LoadingForm(string gifPath)
            {
                FormBorderStyle = FormBorderStyle.None;
                StartPosition = FormStartPosition.CenterScreen;
                ShowInTaskbar = false;
                TopMost = true;

                var pb = new PictureBox();
                pb.SizeMode = PictureBoxSizeMode.AutoSize;
                try
                {
                    if (!string.IsNullOrWhiteSpace(gifPath) && File.Exists(gifPath))
                        pb.Image = Image.FromFile(gifPath);
                }
                catch
                {
                }

                Controls.Add(pb);
                AutoSize = true;
                AutoSizeMode = AutoSizeMode.GrowAndShrink;
                BackColor = Color.White;
            }
        }

        string connectionString = ConfigurationManager.ConnectionStrings["PatientDB"].ConnectionString;
        long nextBillNo = 0;
        string SI_TYPE = string.Empty;

        private void Patient_Report_Load(object sender, EventArgs e)
        {
            //LoadMasterTests();
            BTN_SAVEnPRINT.Hide();
            PNL_MTLIST.Hide();
            panel2.Hide();

            BTN_TESTOK.Hide();

            GetNextBillNumber();
            GetNextDaySr();
            GetNextREPORTNO();
            LoadMasterSubTests();
            CMB_TITLE.Select();

            TXT_PAGE.ContextMenu = new ContextMenu(); // disables right-click menu
            TXT_PAGE.AllowDrop = false; //PREVENT DRAG DROP
            TXT_PAGE.ImeMode = ImeMode.Disable;

        }

        private void LoadMasterSubTests()
        {
            
            string query = "SELECT MST_NAME FROM MASTERSUBTEST"; // optional: filter active only

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (CLB_INVESTIGATION != null)
                            CLB_INVESTIGATION.Items.Clear();

                        while (reader.Read())
                        {
                            string testName = reader["MST_NAME"].ToString();
                            if (CLB_INVESTIGATION != null)
                                CLB_INVESTIGATION.Items.Add(testName);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading investigations: " + ex.Message);
                }
            }
        }

        private string GetSelectedInvestigationsText()
        {
            if (CLB_INVESTIGATION == null)
                return string.Empty;

            var selected = CLB_INVESTIGATION.CheckedItems
                .Cast<object>()
                .Select(x => Convert.ToString(x))
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .ToList();

            return string.Join(",", selected);
        }


        private void GetNextBillNumber()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                try
                {
                    using (SqlCommand cmd = new SqlCommand("dbo.GetNextBillNo", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        object result = cmd.ExecuteScalar();
                        if (result != DBNull.Value && result != null)
                        {
                            nextBillNo = Convert.ToInt64(result);
                            TXT_BILL.Text = Convert.ToString(nextBillNo);
                            return;
                        }
                    }
                }
                catch
                {
                }

                string query = "SELECT ISNULL(MAX(P_BILL_NO), 0) + 1 FROM PATIENTS";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    object result = cmd.ExecuteScalar();
                    if (result != DBNull.Value && result != null)
                    {
                        nextBillNo = Convert.ToInt64(result);
                        TXT_BILL.Text = Convert.ToString(nextBillNo);
                    }
                }
            }
        }

        private void GetNextDaySr()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
                SELECT ISNULL(MAX(P_DAYSR), 0) + 1 AS NextDAYSR
                FROM PATIENTS
                WHERE CAST(P_CREATEDATE AS DATE) = CAST(GETDATE() AS DATE);
                ";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    object result = cmd.ExecuteScalar();
                    TXT_DAYSR.Text = Convert.ToString(result);
                }
            }
        }


        private void GetNextREPORTNO()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
                SELECT ISNULL(MAX(P_REPORT_NO), 0) + 1 AS NextRPTNO
                FROM PATIENTS;
                ";


                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    object result = cmd.ExecuteScalar();
                    TXT_REPORTNO.Text = Convert.ToString(result);
                }
            }
        }



        private void SavePatientInfo(SqlConnection conn, SqlTransaction tran)
        {
            try
            {
                string title = CMB_TITLE.Text.Trim();
                string name = TXT_PNAME.Text.Trim(); 
                float age = string.IsNullOrEmpty(TXT_PAGE.Text.Trim()) ? 0 : Convert.ToSingle(TXT_PAGE.Text.Trim());
                string male = CMB_GENDER.SelectedItem?.ToString();
                string guardian = TXT_GARDIAN.Text.Trim();
                long mobile = string.IsNullOrWhiteSpace(TXT_MOBILE.Text) ? 0 : Convert.ToInt64(TXT_MOBILE.Text.Trim());
                string address = TXT_ADDRESS.Text.Trim();
                decimal billNo;
                if (string.IsNullOrWhiteSpace(TXT_BILL.Text))
                {
                    billNo = Convert.ToDecimal(nextBillNo);
                    TXT_BILL.Text = billNo.ToString();
                }
                else
                {
                    billNo = Convert.ToDecimal(TXT_BILL.Text.Trim());
                    if (billNo <= 0)
                    {
                        billNo = Convert.ToDecimal(nextBillNo);
                        TXT_BILL.Text = billNo.ToString();
                    }
                }
                int daysr = string.IsNullOrEmpty(TXT_DAYSR.Text.Trim()) ? 0 : Convert.ToInt32(TXT_DAYSR.Text.Trim());
                string refNo = TXT_REF.Text.Trim();
                string pathologist = TXT_PATHOLIGIST.Text.Trim();
                string labTechnician = TXT__TECHNICIAN.Text.Trim();
                int labNo = string.IsNullOrEmpty(TXT_LABNO.Text.Trim()) ? 0 : Convert.ToInt32(TXT_LABNO.Text.Trim());
                string investigation = GetSelectedInvestigationsText();
                decimal reportNo = string.IsNullOrEmpty(TXT_REPORTNO.Text.Trim()) ? 0 : Convert.ToDecimal(TXT_REPORTNO.Text.Trim()); // Modify if needed
                string sampleId = TXT_SAMPLEID.Text.Trim(); // Use appropriate control
                string sampleType = CMB_SAMPLETYPE.SelectedItem?.ToString(); // Use appropriate control
                int sampleQty = string.IsNullOrEmpty(TXT_SAMPLEQTY.Text.Trim()) ? 0 : Convert.ToInt32(TXT_SAMPLEQTY.Text.Trim()); // Modify accordingly
                DateTime collectedOn = DTP_COLLECTEDON.Value;
                DateTime receivedOn = DTP_RECIEVEDON.Value;
                DateTime reportOn = DTP_REPORTON.Value;
                string user = Module1.USERS; // Replace with actual user info if needed
                byte status = 1; // Replace with status if applicable
                string flag = "P"; // Example flag value

                // Call the method to insert the patient
                InsertPatient(conn, tran, title, name, age, male, guardian, mobile, address, billNo, daysr,
                    refNo, pathologist, labTechnician, labNo, investigation, reportNo,
                    sampleId, sampleType, sampleQty, collectedOn, receivedOn, reportOn, user, status, flag);
            }
            catch (Exception ex)
            {
                if (tran != null) tran.Rollback();
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void InsertPatient(SqlConnection conn, SqlTransaction tran, string title, string name, float age, string male, string guardian,
            long mobile, string address, decimal billNo, int daysr, string refNo,
            string pathologist, string labTechnician, int labNo, string investigation,
            decimal reportNo, string sampleId, string sampleType, int sampleQty, DateTime collectedOn,
            DateTime receivedOn, DateTime reportOn, string user, byte status, string flag)
        {
            try
            {
                //using (SqlConnection conn = new SqlConnection(connectionString))
                //{
                //    conn.Open();
             using (SqlCommand cmd = new SqlCommand("InsertPatient", conn, tran))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        // Adding parameters to the stored procedure
                        cmd.Parameters.AddWithValue("@P_TITLE", (object)title ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@P_NAME", name);
                        cmd.Parameters.AddWithValue("@P_AGE", (object)age ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@P_MALE", (object)male ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@P_GARDIAN", (object)guardian ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@P_MOBILE", (object)mobile ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@P_ADDRESS", (object)address ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@P_BILL_NO", (object)billNo ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@P_DAYSR", (object)daysr ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@P_REF", (object)refNo ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@P_PATHOLOGIST", (object)pathologist ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@P_LAB_TECHNICIAN", (object)labTechnician ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@P_LAB_NO", (object)labNo ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@P_INVESTIGATION", (object)investigation ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@P_REPORT_NO", (object)reportNo ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@P_SAMPLE_ID", (object)sampleId ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@P_SAMPLE_TYPE", (object)sampleType ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@P_SAMPLE_QTY", (object)sampleQty ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@P_COLLECT_ON", (object)collectedOn ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@P_RECIEVED_ON", (object)receivedOn ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@P_REPORT_ON", (object)reportOn ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@P_USER", (object)user ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@P_STATUS", (object)status ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@P_FLAG", (object)flag ?? DBNull.Value);

                        cmd.ExecuteNonQuery();
                        //MessageBox.Show("Patient inserted successfully!");
                    }
                //}
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }


        public void ClearControls(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is TextBox)
                    ((TextBox)control).Clear();

                else if (control is ComboBox)
                    ((ComboBox)control).SelectedIndex = -1;

                else if (control is DateTimePicker)
                    ((DateTimePicker)control).Value = DateTime.Now;

                else if (control.HasChildren)
                    ClearControls(control); // Recursive call for nested controls
            }
        }


        private void LoadMasterTests()
        {
            PNL_MTLIST.Controls.Clear(); // Clear old controls
            PNL_MTLIST.AutoScroll = true;
            //PNL_MTLIST.WrapContents = false;
            PNL_MTLIST.HorizontalScroll.Enabled = true;
            PNL_MTLIST.VerticalScroll.Enabled = true;

            int x = 10;       // Initial column position
            int y = 10;       // Initial row position
            int itemInColumn = 0;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlCommand cmdMaster = new SqlCommand("SELECT MT_ID, MT_NAME FROM MASTERTEST WHERE MT_STATUS IS NULL", conn);
                SqlDataReader drMaster = cmdMaster.ExecuteReader();

                while (drMaster.Read())
                {
                    int mt_id = Convert.ToInt32(drMaster["MT_ID"]);
                    string mt_name = drMaster["MT_NAME"].ToString();

                    // Create Label
                    Label lbl = new Label();
                    lbl.Text = mt_name;
                    lbl.Location = new Point(x, y);
                    lbl.AutoSize = true;
                    PNL_MTLIST.Controls.Add(lbl);

                    y += 20;

                    // Create CheckedListBox
                    CheckedListBox chkList = new CheckedListBox();
                    chkList.Name = "chkList_" + mt_id;
                    chkList.Location = new Point(x, y);
                    chkList.Size = new Size(200, 100);
                    PNL_MTLIST.Controls.Add(chkList);

                    y += 110; // Move down after each control
                    itemInColumn++;

                    // After 2 items, shift to next column
                    if (itemInColumn % 2 == 0)
                    {
                        x += 220;
                        y = 10;
                    }

                    // Load sub-tests
                    SqlCommand cmdSub = new SqlCommand("SELECT MST_ID, MST_NAME FROM MASTERSUBTEST WHERE MT_IDS = @mtid AND MST_STATUS IS NULL", conn);
                    cmdSub.Parameters.AddWithValue("@mtid", mt_id);
                    SqlDataAdapter da = new SqlDataAdapter(cmdSub);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    foreach (DataRow row in dt.Rows)
                    {
                        chkList.Items.Add(new ListItem
                        {
                            Text = row["MST_NAME"].ToString(),
                            Value = Convert.ToInt32(row["MST_ID"])
                        });
                    }
                }

                drMaster.Close();
            }
        }


        // Helper class for item-value pair
        public class ListItem
        {
            public string Text { get; set; }
            public int Value { get; set; }

            public override string ToString() => Text;
        }

       
        private void BTN_ADDTEST_Click(object sender, EventArgs e)
        {
            BTN_SAVEPATIENT.Hide();
            BTN_SAVEnPRINT.Hide();
            panel2.Hide();
            LoadMasterTests();
            PNL_MTLIST.Show();
            BTN_TESTOK.Show();

        }


        private async void BTN_SAVEnPRINT_Click(object sender, EventArgs e)
        {
            if (!ValidatePatientInputs())
                return;

           
            // Check if all TextBoxes are empty
            bool allEmpty = true;
            foreach (Control ctrl in panel2.Controls)
            {
                if (ctrl is TextBox txt && !string.IsNullOrWhiteSpace(txt.Text))
                {
                    allEmpty = false;
                    break;
                }
            }

            if (allEmpty)
            {
                MessageBox.Show("At least one result field must be filled before saving.", "No Data Entered", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check if some TextBoxes are empty (not all)
            bool someEmpty = panel2.Controls.OfType<TextBox>().Any(t => string.IsNullOrWhiteSpace(t.Text));

            if (someEmpty)
            {
                DialogResult result = MessageBox.Show("Some result fields are empty.\nDo you still want to save the filled results only?",
                                                      "Incomplete Data",
                                                      MessageBoxButtons.YesNo,
                                                      MessageBoxIcon.Question);
                if (result == DialogResult.No)
                    return;
            }

            SqlTransaction tran = null;
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    tran = conn.BeginTransaction();
                    SavePatientInfo(conn, tran);
                    int inv_id=0;

                    foreach (Control ctrl in panel2.Controls)
                    {
                        if (ctrl is TextBox txt && txt.Name.StartsWith("txt_"))
                        {

                            // Only proceed if text is not empty
                            if (!string.IsNullOrWhiteSpace(txt.Text.Trim()))
                            {
                                string[] parts = txt.Name.Split('_');

                                bool isInvestigation = parts.Length == 3 && parts[1] == "inv";
                                bool isSubInvestigation = parts.Length == 2;

                                
                                if (isInvestigation)
                                {
                                     inv_id = Convert.ToInt32(parts[2]);
                                    string result = txt.Text.Trim();
                                    //MessageBox.Show("1");
                                    // TODO: Insert investigation row
                                    InsertIntoPatientTest(conn, tran, nextBillNo, inv_id, null, result, true);

                                    var results = CheckByInvId(inv_id);

                                    if (results.exists)
                                    {
                                        string si_type = results.si_type;
                                        int si_ids = results.si_ids;

                                        if (si_type == "+VE -VE")
                                        {
                                            InsertIntoPatientPosNegativeTest(conn, tran, nextBillNo, inv_id, si_ids, result, false);
                                        }
                                    }

                                }
                                else if (isSubInvestigation)
                                {
                                    int si_id = Convert.ToInt32(parts[1]);
                                    string resultS = txt.Text.Trim();

                                    int invIdForSub = inv_id;
                                    if (txt.Tag is int tagInvId)
                                        invIdForSub = tagInvId;

                                    // TODO: Insert subinvestigation row
                                    InsertIntoPatientTest(conn, tran, nextBillNo, invIdForSub, si_id, resultS, false);
                                }
                            }
                        }
                    }

                    tran.Commit();
                    MessageBox.Show("Results saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                }
                int billNoInt = Convert.ToInt32(TXT_BILL.Text.Trim());

                string outputPath = Application.StartupPath + "/PatientReport/" + TXT_BILL.Text.Trim() + "_" + DateTime.Now.ToString("ddMMyyyy") + ".pdf";
                string driveCredPath = Module1.GetPreferredDriveCredentialsPath();

                //string loaderGifPath = Application.StartupPath + "/Image/Bar Loader.gif";
                //LoadingForm loader = null;
                //try
                //{
                //    loader = new LoadingForm(loaderGifPath);
                //    loader.Show();
                //    loader.Refresh();
                //    await Task.Run(() =>
                //    {
                Module1.GeneratePatientReportOrgnl(billNoInt, connectionString, outputPath);
                //    });
                //}
                //finally
                //{
                //    try
                //    {
                //        if (loader != null)
                //        {
                //            loader.Close();
                //            loader.Dispose();
                //        }
                //    }
                //    catch
                //    {
                //    }
                //}

                SI_TYPE = "";

                PNL_MTLIST.Hide();
                panel2.Hide();
                dgvWidal.Rows.Clear();
                dgvWidal.Visible = false;
                //BTN_SAVEPATIENT.Show();
                BTN_SAVEnPRINT.Hide();

                GetNextBillNumber();
                GetNextDaySr();
                GetNextREPORTNO();
                try
                {
                    if (CLB_INVESTIGATION != null)
                    {
                        for (int i = 0; i < CLB_INVESTIGATION.Items.Count; i++)
                            CLB_INVESTIGATION.SetItemChecked(i, false);
                    }
                }
                catch
                {
                }
            }
            
            catch (Exception ex)
            {
                if (tran != null && tran.Connection != null) tran.Rollback();
                MessageBox.Show("Error saving results: " + ex.Message);
            }

        }

        public (bool exists, string si_type, int si_ids) CheckByInvId(int inv_id)
        {
            bool exists = false;
            string si_type = string.Empty;
            int si_ids = 0;

            string query = "SELECT TOP 1 SI_ID, SI_TYPE FROM SUBINVESTIGATION WHERE inv_ids = @inv_id AND SI_TYPE = '+VE -VE' AND SI_HEADER = 'WIDAL TEST'";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@inv_id", inv_id);

                try
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            exists = true;
                            si_type = reader["SI_TYPE"]?.ToString();
                            si_ids = Convert.ToInt32(reader["SI_ID"]);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }

            return (exists, si_type, si_ids);
        }


        private void InsertIntoPatientTest(SqlConnection conn, SqlTransaction tran, long patientId, int? invId, int? siId, string result, bool isInvestigation)
        {
            SqlCommand cmd = new SqlCommand("INSERT INTO PATIENT_TEST "+
                            "(PT_IDS, MT_IDS, MST_IDS, INV_IDS, SI_IDS, "+
                             "PT_NAME, PT_RESULT, PT_UNIT, PT_MINVALUE, PT_MAXVALUE, SI_HEADER, "+
                             "PT_TYPE, PT_ANTIGEN, PT_T20, PT_T40, PT_T80, PT_T160, PT_T320) "+
                            "VALUES "+
                             "(@pid, @mtid, @mstid, @invid, @siid, "+
                             "@testname, @result, @unit, @min, @max, @header, "+
                             "@pttype, @antigen, @t20, @t40, @t80, @t160, @t320)", conn, tran);
            //MessageBox.Show("2");
            DataRow inv = GetInvestigationById(invId.Value);

            int? mtid = inv["MT_IDS"] != DBNull.Value ? Convert.ToInt32(inv["MT_IDS"]) : (int?)null;
            int? mstid = inv["MST_IDS"] != DBNull.Value ? Convert.ToInt32(inv["MST_IDS"]) : (int?)null;

            cmd.Parameters.AddWithValue("@pid", patientId);
            cmd.Parameters.AddWithValue("@mtid", mtid.HasValue ? (object)mtid.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@mstid", mstid.HasValue ? (object)mstid.Value : DBNull.Value);
            
            if (isInvestigation)
            {
                cmd.Parameters.AddWithValue("@invid", invId.HasValue ? (object)invId.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@testname", inv["INV_NAME"] ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@result", result);
                cmd.Parameters.AddWithValue("@unit", inv["INV_UNIT"] ?? DBNull.Value);

                if (CMB_GENDER.SelectedItem.ToString() == "MALE")
                {
                    cmd.Parameters.AddWithValue("@min", inv["INV_MINVALUE"] ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@max", inv["INV_MAXVALUE"] ?? DBNull.Value);
                }
                else if (CMB_GENDER.SelectedItem.ToString() == "FEMALE")
                {
                    cmd.Parameters.AddWithValue("@min", inv["INV_FMINV"] ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@max", inv["INV_FMAXV"] ?? DBNull.Value);
                }
                else if (CMB_GENDER.SelectedItem.ToString() == "CHILD")
                {
                    cmd.Parameters.AddWithValue("@min", inv["INV_CHMINV"] ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@max", inv["INV_CHMAXV"] ?? DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@pttype", "VALUE");
                cmd.Parameters.AddWithValue("@header", DBNull.Value);
                // Antigen/titres blank for normal case
                cmd.Parameters.AddWithValue("@siid", DBNull.Value);
                cmd.Parameters.AddWithValue("@antigen", DBNull.Value);
                cmd.Parameters.AddWithValue("@t20", DBNull.Value);
                cmd.Parameters.AddWithValue("@t40", DBNull.Value);
                cmd.Parameters.AddWithValue("@t80", DBNull.Value);
                cmd.Parameters.AddWithValue("@t160", DBNull.Value);
                cmd.Parameters.AddWithValue("@t320", DBNull.Value);

                cmd.ExecuteNonQuery();
                //MessageBox.Show("3");
            }
            else
            {
                
                //MessageBox.Show("4");
                DataRow si = GetSubInvestigationById(siId.Value);
                cmd.Parameters.AddWithValue("@invid",  DBNull.Value);
                cmd.Parameters.AddWithValue("@testname", si["SI_NAME"]);
                cmd.Parameters.AddWithValue("@result", result);
                cmd.Parameters.AddWithValue("@siid", siId);
                cmd.Parameters.AddWithValue("@unit", si["SI_UNIT"] ?? DBNull.Value);

                if (CMB_GENDER.SelectedItem.ToString() == "MALE")
                {
                    cmd.Parameters.AddWithValue("@min", si["SI_MINVALUE"] ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@max", si["SI_MAXVALUE"] ?? DBNull.Value);
                }
                else if (CMB_GENDER.SelectedItem.ToString() == "FEMALE")
                {
                    cmd.Parameters.AddWithValue("@min", si["SI_FMINV"] ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@max", si["SI_FMAXV"] ?? DBNull.Value);
                }
                else if (CMB_GENDER.SelectedItem.ToString() == "CHILD")
                {
                    cmd.Parameters.AddWithValue("@min", si["SI_CHMINV"] ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@max", si["SI_CHMAXV"] ?? DBNull.Value);
                }
                cmd.Parameters.AddWithValue("@header", si["SI_HEADER"] ?? DBNull.Value);
                // Antigen/titres blank for normal case
                cmd.Parameters.AddWithValue("@pttype", "VALUE");
                cmd.Parameters.AddWithValue("@antigen", DBNull.Value);
                cmd.Parameters.AddWithValue("@t20", DBNull.Value);
                cmd.Parameters.AddWithValue("@t40", DBNull.Value);
                cmd.Parameters.AddWithValue("@t80", DBNull.Value);
                cmd.Parameters.AddWithValue("@t160", DBNull.Value);
                cmd.Parameters.AddWithValue("@t320", DBNull.Value);

                cmd.ExecuteNonQuery();
            }

        }

        private void InsertIntoPatientPosNegativeTest(SqlConnection conn, SqlTransaction tran, long patientId, int? invId, int? siId, string result, bool isInvestigation)
        {
            SqlCommand cmd = new SqlCommand("INSERT INTO PATIENT_TEST " +
                            "(PT_IDS, MT_IDS, MST_IDS, INV_IDS, SI_IDS, " +
                             "PT_NAME, PT_RESULT, PT_UNIT, PT_MINVALUE, PT_MAXVALUE, SI_HEADER, " +
                             "PT_TYPE, PT_ANTIGEN, PT_T20, PT_T40, PT_T80, PT_T160, PT_T320) " +
                            "VALUES " +
                             "(@pid, @mtid, @mstid, @invid, @siid, " +
                             "@testname, @result, @unit, @min, @max, @header, " +
                             "@pttype, @antigen, @t20, @t40, @t80, @t160, @t320)", conn, tran);

            if (!invId.HasValue || !siId.HasValue)
                return;

            DataRow inv = GetInvestigationById(invId.Value);
            DataRow si = GetSubInvestigationById(siId.Value);

            int? mtid = inv["MT_IDS"] != DBNull.Value ? Convert.ToInt32(inv["MT_IDS"]) : (int?)null;
            int? mstid = inv["MST_IDS"] != DBNull.Value ? Convert.ToInt32(inv["MST_IDS"]) : (int?)null;

            foreach (DataGridViewRow row in dgvWidal.Rows)
            {
                if (row.IsNewRow) continue;

                string antigen = row.Cells["PT_ANTIGEN"].Value?.ToString();
                string t20 = row.Cells["PT_T20"].Value?.ToString();
                string t40 = row.Cells["PT_T40"].Value?.ToString();
                string t80 = row.Cells["PT_T80"].Value?.ToString();
                string t160 = row.Cells["PT_T160"].Value?.ToString();
                string t320 = row.Cells["PT_T320"].Value?.ToString();

                bool allEmpty = string.IsNullOrEmpty(t20) &&
                                string.IsNullOrEmpty(t40) &&
                                string.IsNullOrEmpty(t80) &&
                                string.IsNullOrEmpty(t160) &&
                                string.IsNullOrEmpty(t320);

                if (allEmpty)
                    continue;

                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@pid", patientId);
                cmd.Parameters.AddWithValue("@mtid", mtid.HasValue ? (object)mtid.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@mstid", mstid.HasValue ? (object)mstid.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@invid", invId.Value);
                cmd.Parameters.AddWithValue("@siid", siId.Value);

                cmd.Parameters.AddWithValue("@testname", si["SI_NAME"] ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@result", DBNull.Value);
                cmd.Parameters.AddWithValue("@unit", DBNull.Value);
                cmd.Parameters.AddWithValue("@min", DBNull.Value);
                cmd.Parameters.AddWithValue("@max", DBNull.Value);
                cmd.Parameters.AddWithValue("@header", "WIDAL TEST");

                cmd.Parameters.AddWithValue("@pttype", "+VE -VE");
                cmd.Parameters.AddWithValue("@antigen", string.IsNullOrWhiteSpace(antigen) ? (object)DBNull.Value : antigen);
                cmd.Parameters.AddWithValue("@t20", string.IsNullOrWhiteSpace(t20) ? (object)DBNull.Value : t20);
                cmd.Parameters.AddWithValue("@t40", string.IsNullOrWhiteSpace(t40) ? (object)DBNull.Value : t40);
                cmd.Parameters.AddWithValue("@t80", string.IsNullOrWhiteSpace(t80) ? (object)DBNull.Value : t80);
                cmd.Parameters.AddWithValue("@t160", string.IsNullOrWhiteSpace(t160) ? (object)DBNull.Value : t160);
                cmd.Parameters.AddWithValue("@t320", string.IsNullOrWhiteSpace(t320) ? (object)DBNull.Value : t320);

                cmd.ExecuteNonQuery();
            }
        }

        private DataRow GetInvestigationById(int invId)
        {
            // You can optimize with caching
            using (SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM INVESTIGATION WHERE INV_ID = @id", connectionString))
            {
                da.SelectCommand.Parameters.AddWithValue("@id", invId);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt.Rows[0];
            }
        }

        private DataRow GetSubInvestigationById(int siId)
        {
            using (SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM SUBINVESTIGATION WHERE SI_ID = @id", connectionString))
            {
                da.SelectCommand.Parameters.AddWithValue("@id", siId);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt.Rows[0];
            }
        }

      
        private bool ValidateCheckedListBoxSelection()
        {
            return true;
        }

        private void BTN_TESTOK_Click(object sender, EventArgs e)
        {
            panel2.AutoScroll = true;
            panel2.HorizontalScroll.Enabled = true;
            panel2.VerticalScroll.Enabled = true;


            int x = 20;
            int y = 10;
            int controlCount = 0;

            int maxRight = 0;
            int maxBottom = 0;

            
            // Check if any test is selected
            int totalCheckedItems = PNL_MTLIST.Controls
                .OfType<CheckedListBox>()
                .Sum(clb => clb.CheckedItems.Count);

            if (totalCheckedItems == 0)
            {
                MessageBox.Show("Please select at least one test before proceeding.",
                    "No Test Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateCheckedListBoxSelection())
            {
                return; // ❌ Exit here if validation failed
            }

            // Proceed if at least one is selected
            panel2.Controls.Clear();
            panel2.Visible = true;
            BTN_SAVEnPRINT.Show();
            BTN_TESTOK.Hide();

            foreach (CheckedListBox chkList in PNL_MTLIST.Controls.OfType<CheckedListBox>())
            {
                foreach (var item in chkList.CheckedItems)
                {
                   
                    var listItem = (ListItem)item;
                    int mst_id = listItem.Value;

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        // Get Investigations for that MST_ID
                        SqlCommand cmdInv = new SqlCommand("SELECT INV_ID, INV_NAME FROM INVESTIGATION WHERE MST_IDS = @mstid AND INV_STATUS IS NULL", conn);
                        cmdInv.Parameters.AddWithValue("@mstid", mst_id);
                        SqlDataAdapter daInv = new SqlDataAdapter(cmdInv);
                        DataTable dtInv = new DataTable();
                        daInv.Fill(dtInv);

                        
                        foreach (DataRow invRow in dtInv.Rows)
                        {
                            int inv_id = Convert.ToInt32(invRow["INV_ID"]);
                            string inv_name = invRow["INV_NAME"].ToString();

                            // Investigation Label
                            Label lblInv = new Label
                            {
                                Text = inv_name,
                                Location = new Point(x, y),
                                AutoSize = true
                            };
                            panel2.Controls.Add(lblInv);

                            maxRight = Math.Max(maxRight, lblInv.Right);
                            maxBottom = Math.Max(maxBottom, lblInv.Bottom);

                            // Investigation TextBox
                            TextBox txtInv = new TextBox
                            {
                                Name = "txt_inv_" + inv_id,
                                Location = new Point(x + 164, y - 3),
                                Size = new Size(100, 20)
                            };
                            panel2.Controls.Add(txtInv);

                            maxRight = Math.Max(maxRight, txtInv.Right);
                            maxBottom = Math.Max(maxBottom, txtInv.Bottom);

                            y += 20;
                            controlCount++;

                            if (controlCount % 10 == 0)
                            {
                                x += 300;  // Shift to next column
                                y = 0;
                            }
                            //y += 10;
                            // Get SubInvestigations
                            SqlCommand cmdSub = new SqlCommand("SELECT SI_ID, SI_NAME, SI_TYPE FROM SUBINVESTIGATION WHERE INV_IDS = @invid AND SI_STATUS IS NULL", conn);
                            cmdSub.Parameters.AddWithValue("@invid", inv_id);
                            SqlDataAdapter daSub = new SqlDataAdapter(cmdSub);
                            DataTable dtSub = new DataTable();
                            daSub.Fill(dtSub);

                            
                            foreach (DataRow subRow in dtSub.Rows)
                            {
                                y += 10;
                                string si_name = subRow["SI_NAME"].ToString();
                                int si_id = Convert.ToInt32(subRow["SI_ID"]);
                                SI_TYPE = subRow["SI_TYPE"].ToString();
                                //int SICNT = 0;

                                if (SI_TYPE == "+VE -VE")
                                {

                                    LoadWidalGridFromDB(inv_id);   // INV_ID ke hisaab se WIDAL antigens fetch karo

                                    dgvWidal.Visible = true;
                                    dgvWidal.BringToFront();

                                    continue;
                                }
                                else
                                {
                                    // normal textbox wala flow
                                

                                    // SubInvestigation Label
                                    Label lblSI = new Label
                                    {
                                        Text = si_name,
                                        Location = new Point(x, y),
                                        AutoSize = true
                                    };
                                    panel2.Controls.Add(lblSI);

                                    maxRight = Math.Max(maxRight, lblSI.Right);
                                    maxBottom = Math.Max(maxBottom, lblSI.Bottom);

                                    // SubInvestigation TextBox
                                    TextBox txt = new TextBox
                                    {
                                        Name = "txt_" + si_id,
                                        Location = new Point(x + 164, y - 3),
                                        Size = new Size(100, 20)
                                    };
                                    txt.Tag = inv_id;
                                    panel2.Controls.Add(txt);

                                    maxRight = Math.Max(maxRight, txt.Right);
                                    maxBottom = Math.Max(maxBottom, txt.Bottom);

                                    y += 20;
                                    controlCount++;

                                    if (controlCount % 10 == 0)
                                    {
                                        x += 300;  // Shift column
                                        y = 0;
                                    }
                                }
                            }
                            y += 10; // spacing
                        }
                        
                    }

                }
                
            }
            PNL_MTLIST.Visible = false;
            PNL_MTLIST.Controls.Clear();

            panel2.AutoScrollMinSize = new Size(maxRight + 20, maxBottom + 20);
            
        }

        private void LoadWidalGridFromDB(int invId)
        {
            dgvWidal.Rows.Clear();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT SI_ID, SI_NAME FROM SUBINVESTIGATION WHERE INV_IDS=@invid AND SI_TYPE='+VE -VE' AND SI_STATUS IS NULL", conn);
                cmd.Parameters.AddWithValue("@invid", invId);

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    int siId = dr.GetInt32(0);
                    string antigenName = dr.GetString(1);

                    int rowIndex = dgvWidal.Rows.Add();
                    dgvWidal.Rows[rowIndex].Cells["PT_ANTIGEN"].Value = antigenName;
                    dgvWidal.Rows[rowIndex].Tag = siId;   // si_id ko Tag me store kar liya mapping ke liye
                }
                dr.Close();
            }
            dgvWidal.EditMode = DataGridViewEditMode.EditOnEnter;

            // Ab titres wale columns (+ / -) set kar do
            foreach (DataGridViewRow row in dgvWidal.Rows)
            {
                for (int i = 1; i < dgvWidal.Columns.Count; i++)
                {
                    DataGridViewComboBoxCell combo = new DataGridViewComboBoxCell();
                    combo.Items.AddRange(new string[] { "+", "-" });
                    combo.DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton;
                    row.Cells[i] = combo;
                }
            }
        }


        private void BTN_SAVEPATIENT_Click(object sender, EventArgs e)
        {
            if (!ValidatePatientInputs())
                return;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction tran = null;
                tran = conn.BeginTransaction();
                SavePatientInfo(conn, tran);
                tran.Commit();
            }

            GetNextBillNumber();
            GetNextDaySr();
            GetNextREPORTNO();
        }

        private bool ValidatePatientInputs()
        {
            StringBuilder errors = new StringBuilder();

            // Patient Name
            if (string.IsNullOrWhiteSpace(TXT_PNAME.Text))
                errors.AppendLine("Patient name is required.");

            // Age
            if (!float.TryParse(TXT_PAGE.Text.Trim(), out float age) || age < 0 || age > 120)
                errors.AppendLine("Enter a valid age between 0 and 120.");

            // Gender
            if (string.IsNullOrWhiteSpace(CMB_GENDER.Text))
                errors.AppendLine("Gender is required.");

            
            // Investigation
            if (CLB_INVESTIGATION == null || CLB_INVESTIGATION.CheckedItems.Count == 0)
                errors.AppendLine("Select at least one Investigation.");

           
            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(), "Validation Errors", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void BTN_REFRESH_Click(object sender, EventArgs e)
        {

            dgvWidal.Rows.Clear();
            dgvWidal.Visible = false;
            BTN_SAVEnPRINT.Hide();
            PNL_MTLIST.Hide();
            BTN_TESTOK.Hide();
            panel2.Hide();
           //BTN_SAVEPATIENT.Show();

            // For a GroupBox
            ClearControls(GroupBox1);
            ClearControls(groupBox2);

            ClearControls(PNL_MTLIST);
            ClearControls(panel2);

            try
            {
                if (CLB_INVESTIGATION != null)
                {
                    for (int i = 0; i < CLB_INVESTIGATION.Items.Count; i++)
                        CLB_INVESTIGATION.SetItemChecked(i, false);
                }
            }
            catch
            {
            }

            GetNextBillNumber();
            GetNextDaySr();
            GetNextREPORTNO();
        }

        private void BTN_EXIT_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CMB_TITLE_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                TXT_PNAME.Focus();
            }
        }

        private void TXT_PNAME_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                TXT_PAGE.Focus();
            }
        }

        private void TXT_PAGE_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                CMB_GENDER.Focus();
            }
            // Disable Ctrl+C, Ctrl+V, Ctrl+X
            if (e.Control && (e.KeyCode == Keys.C || e.KeyCode == Keys.V || e.KeyCode == Keys.X))
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
            }
        }

        private void CMB_GENDER_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                TXT_GARDIAN.Focus();
            }
        }

        private void TXT_GARDIAN_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                TXT_MOBILE.Focus();
            }
        }

        private void TXT_MOBILE_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                TXT_ADDRESS.Focus();
            }
        }

        private void TXT_ADDRESS_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                TXT_REF.Focus();
            }
        }

        private void TXT_REF_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                TXT_PATHOLIGIST.Focus();
            }
        }

        private void TXT_PATHOLIGIST_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                TXT__TECHNICIAN.Focus();
            }
        }

        private void TXT__TECHNICIAN_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                TXT_LABNO.Focus();
            }
        }

        private void TXT_LABNO_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (CLB_INVESTIGATION != null)
                    CLB_INVESTIGATION.Focus();
                else
                    CLB_INVESTIGATION.Focus();
            }
        }

        private void TXT_INVESTIGATION_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                TXT_SAMPLEID.Focus();
            }
        }

        private void TXT_SAMPLEID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                CMB_SAMPLETYPE.Focus();
            }
        }

        private void CMB_SAMPLETYPE_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                TXT_SAMPLEQTY.Focus();
            }
        }

        private void TXT_SAMPLEQTY_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                DTP_COLLECTEDON.Focus();
            }
        }

        private void DTP_COLLECTEDON_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                DTP_RECIEVEDON.Focus();
            }
        }

        private void DTP_RECIEVEDON_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                DTP_REPORTON.Focus();
            }
        }

        private void DTP_REPORTON_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BTN_ADDTEST.Focus();
            }
        }

        private void CMB_INVESTIGATION_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                TXT_SAMPLEID.Focus();
            }
        }

        private void CLB_INVESTIGATION_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                TXT_SAMPLEID.Focus();
            }
        }

        private void TXT_PAGE_KeyPress(object sender, KeyPressEventArgs e)
        {
            //// Allow only digits and control keys (like Backspace)
            //if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            //{
            //    e.Handled = true; // Block the character
            //}

            // Allow control keys (like Backspace)
            if (char.IsControl(e.KeyChar))
            {
                return;
            }

            // Allow digits
            if (char.IsDigit(e.KeyChar))
            {
                return;
            }

            // Allow one decimal point
            if (e.KeyChar == '.' && !((TextBox)sender).Text.Contains("."))
            {
                return;
            }

            // Otherwise, block the character
            e.Handled = true;
        }
       

    }
}
