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
using System.IO;
using System.Diagnostics;

namespace Pathology
{
    public partial class REPORT : Form
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["PatientDB"].ConnectionString;
        private Timer progressTimer;
        private int progressValue;
        private string progressBaseStatus;

        public REPORT()
        {
            InitializeComponent();

            this.Load += REPORT_Load;
            btnSearch.Click += btnSearch_Click;
            btnClear.Click += btnClear_Click;
            btnDownloadPdf.Click += btnDownloadPdf_Click;
            dgvPatients.CellDoubleClick += dgvPatients_CellDoubleClick;
        }

        private void REPORT_Load(object sender, EventArgs e)
        {
            dtFrom.Value = DateTime.Today;
            dtTo.Value = DateTime.Today;
            progressBar.Style = ProgressBarStyle.Blocks;
            progressBar.Minimum = 0;
            progressBar.Maximum = 100;
            progressBar.Value = 0;
            lblStatus.Text = "Ready";
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            await SearchAsync();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtBillNo.Text = "";
            txtPatient.Text = "";
            dtFrom.Value = DateTime.Today;
            dtTo.Value = DateTime.Today;
            dgvPatients.DataSource = null;
            lblStatus.Text = "Ready";
        }

        private async Task SearchAsync()
        {
            try
            {
                StartProgress("Searching...");

                string billText = (txtBillNo.Text ?? "").Trim();
                string patientText = (txtPatient.Text ?? "").Trim();
                DateTime from = dtFrom.Value.Date;
                DateTime to = dtTo.Value.Date;
                if (to < from)
                {
                    DateTime t = from;
                    from = to;
                    to = t;
                }
                DateTime toEnd = to.AddDays(1).AddSeconds(-1);

                DataTable dt = await Task.Run(() =>
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.Connection = conn;
                        StringBuilder sb = new StringBuilder();
                        sb.Append(@"SELECT TOP 500
    P_BILL_NO,
    P_NAME,
    P_AGE,
    P_MALE AS P_GENDER,
    P_MOBILE,
    P_CREATEDATE,
    P_DAYSR
FROM PATIENTS
WHERE 1=1");

                        if (!string.IsNullOrWhiteSpace(billText))
                        {
                            sb.Append(" AND P_BILL_NO = @billNo");
                            cmd.Parameters.AddWithValue("@billNo", billText);
                        }

                        if (!string.IsNullOrWhiteSpace(patientText))
                        {
                            sb.Append(" AND P_NAME LIKE @pname");
                            cmd.Parameters.AddWithValue("@pname", "%" + patientText + "%");
                        }

                        sb.Append(" AND P_CREATEDATE >= @fromDate AND P_CREATEDATE <= @toDate");
                        cmd.Parameters.AddWithValue("@fromDate", from);
                        cmd.Parameters.AddWithValue("@toDate", toEnd);
                        sb.Append(" ORDER BY P_CREATEDATE DESC");
                        cmd.CommandText = sb.ToString();

                        DataTable t = new DataTable();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(t);
                        }
                        return t;
                    }
                });

                dgvPatients.DataSource = dt;
                lblStatus.Text = "Found: " + dt.Rows.Count;
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Search failed";
                MessageBox.Show(ex.Message, "REPORT", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                StopProgress("Ready");
            }
        }

        private async void btnDownloadPdf_Click(object sender, EventArgs e)
        {
            await DownloadSelectedPdfAsync();
        }

        private async void dgvPatients_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                await DownloadSelectedPdfAsync();
        }

        private async Task DownloadSelectedPdfAsync()
        {
            if (dgvPatients.CurrentRow == null)
                return;

            object billObj = dgvPatients.CurrentRow.Cells["P_BILL_NO"].Value;
            if (billObj == null || billObj == DBNull.Value)
                return;

            int billNo;
            if (!int.TryParse(Convert.ToString(billObj), out billNo))
                return;

            string patientName = "";
            try
            {
                object pn = dgvPatients.CurrentRow.Cells["P_NAME"].Value;
                patientName = Convert.ToString(pn);
            }
            catch
            {
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PDF Files (*.pdf)|*.pdf";
                sfd.DefaultExt = "pdf";
                sfd.FileName = "Report_" + billNo + ".pdf";
                if (sfd.ShowDialog(this) != DialogResult.OK)
                    return;

                string outputPath = Path.Combine(Application.StartupPath, "PatientReport", billNo + "_" + DateTime.Now.ToString("ddMMyyyy") + ".pdf");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
                Module1.GeneratePatientReportOrgnl(billNo, connectionString, outputPath, false);

                CompleteProgress("Generating PDF...");

                MessageBox.Show("PDF created successfully!\n" + outputPath,
                    "PATIENT REPORT",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                lblStatus.Text = "Saved: " + Path.GetFileName(outputPath);
                try
                {
                    Process.Start(new ProcessStartInfo()
                    {
                        FileName = outputPath,
                        UseShellExecute = true
                    });
                }
                catch (Exception ex)
                {
                    lblStatus.Text = "PDF failed";
                    MessageBox.Show(ex.Message, "REPORT", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    StopProgress("Ready");
                }
            }
        }

        private void CompleteProgress(string baseStatus)
        {
            if (progressTimer != null)
                progressTimer.Stop();

            progressBaseStatus = baseStatus;
            progressValue = 100;
            progressBar.Style = ProgressBarStyle.Continuous;
            progressBar.Value = 100;
            lblStatus.Text = progressBaseStatus + " " + progressValue + "%";
        }

        private void StartProgress(string status)
        {
            SetBusy(true, status);

            progressBaseStatus = status;
            progressValue = 0;
            progressBar.Style = ProgressBarStyle.Continuous;
            progressBar.Value = 0;

            if (progressTimer == null)
            {
                progressTimer = new Timer();
                progressTimer.Interval = 120;
                progressTimer.Tick += (s, e) =>
                {
                    if (progressValue < 95)
                        progressValue += 1;
                    if (progressValue > 95)
                        progressValue = 95;
                    progressBar.Value = progressValue;
                    lblStatus.Text = progressBaseStatus + " " + progressValue + "%";
                };
            }

            progressTimer.Start();
        }

        private void StopProgress(string finalStatus)
        {
            if (progressTimer != null)
                progressTimer.Stop();

            progressValue = 100;
            progressBar.Style = ProgressBarStyle.Blocks;
            progressBar.Value = 100;
            lblStatus.Text = finalStatus;
            SetBusy(false, finalStatus);

            progressBar.Value = 0;
        }

        private void SetBusy(bool isBusy, string status)
        {
            lblStatus.Text = status;
            btnSearch.Enabled = !isBusy;
            btnClear.Enabled = !isBusy;
            btnDownloadPdf.Enabled = !isBusy;
            dgvPatients.Enabled = !isBusy;

            if (!isBusy)
            {
                progressBar.Style = ProgressBarStyle.Blocks;
                progressBar.Value = 0;
            }
        }
    }
}
