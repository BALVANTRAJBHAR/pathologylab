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

namespace Pathology
{
    public partial class MDIParent1 : Form
    {
        private int childFormNumber = 0;
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["PatientDB"].ConnectionString;
        private Timer statusTimer;

        public MDIParent1()
        {
            InitializeComponent();
        }

        private void MDIParent1_Load(object sender, EventArgs e)
        {
            ApplyStatusIcons();
            RefreshStatusPanel();
            _ = RefreshLocationAndTemperatureAsync();

            statusTimer = new Timer();
            statusTimer.Interval = 15000;
            statusTimer.Tick += async (s, args) =>
            {
                RefreshStatusPanel();
                await RefreshLocationAndTemperatureAsync();
            };
            statusTimer.Start();
        }

        private void ApplyStatusIcons()
        {
            TryApplyIcon(lblLocation, "location.png");
            TryApplyIcon(lblTemperature, "temperature.png");
        }

        private void TryApplyIcon(Label label, string fileName)
        {
            try
            {
                if (label == null)
                    return;

                string fullPath = Path.Combine(Application.StartupPath, fileName);
                if (!File.Exists(fullPath))
                    return;

                using (var img = Image.FromFile(fullPath))
                {
                    label.Image = new Bitmap(img);
                }

                label.ImageAlign = ContentAlignment.MiddleLeft;
                label.TextAlign = ContentAlignment.MiddleLeft;
                label.Padding = new Padding(18, 0, 0, 0);
            }
            catch
            {
            }
        }

        private async Task RefreshLocationAndTemperatureAsync()
        {
            await Module1.UpdateLocationAndTemperatureAsync();
            if (this.IsDisposed)
                return;

            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(RefreshStatusPanel));
                return;
            }

            RefreshStatusPanel();
        }

        private void RefreshStatusPanel()
        {
            string username = string.IsNullOrWhiteSpace(Module1.USERS) ? "USER" : Module1.USERS;
            lblWelcome.Text = "* WELCOME : " + username;

            string location = Module1.LOCATION;
            if (string.IsNullOrWhiteSpace(location))
                location = "N/A";
            lblLocation.Text = (lblLocation.Image != null)
                ? ("Location : " + location)
                : ("+ Location : " + "📍 " + location);

            string temp = string.IsNullOrWhiteSpace(Module1.TEMPERATURE) ? "N/A" : Module1.TEMPERATURE;
            lblTemperature.Text = (lblTemperature.Image != null)
                ? temp
                : ("️Temperature " + "🌡 " + temp);

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    using (SqlCommand cmdDay = new SqlCommand(@"SELECT ISNULL(MAX(P_DAYSR),0)
                    FROM PATIENTS
                    WHERE CONVERT(date, P_CREATEDATE) = CONVERT(date, GETDATE())", conn))
                    {
                        object v = cmdDay.ExecuteScalar();
                        int daySr = (v == null || v == DBNull.Value) ? 0 : Convert.ToInt32(v);
                        lblDaySr.Text = "> DAY SR NO : " + daySr;
                    }

                    using (SqlCommand cmdCount = new SqlCommand(@"SELECT COUNT(1)
                    FROM PATIENTS
                    WHERE CONVERT(date, P_CREATEDATE) = CONVERT(date, GETDATE())", conn))
                    {
                        object v = cmdCount.ExecuteScalar();
                        int cnt = (v == null || v == DBNull.Value) ? 0 : Convert.ToInt32(v);
                        lblReportCount.Text = "# REPORT COUNT : " + cnt;
                    }
                }
            }
            catch
            {
            }
        }

        private void ShowNewForm(object sender, EventArgs e)
        {
            Form childForm = new Form();
            childForm.MdiParent = this;
            childForm.Text = "Window " + childFormNumber++;
            childForm.Show();
        }

        private void OpenFile(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            openFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            if (openFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string FileName = openFileDialog.FileName;
            }
        }

        private void SaveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string FileName = saveFileDialog.FileName;
            }
        }

        private void ExitToolsStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CutToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void CopyToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void PasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void ToolBarToolStripMenuItem_Click(object sender, EventArgs e)
        {
           // ''toolStrip.Visible = toolBarToolStripMenuItem.Checked;
        }

        private void StatusBarToolStripMenuItem_Click(object sender, EventArgs e)
        {
           // statusStrip.Visible = statusBarToolStripMenuItem.Checked;
        }

        private void CascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.Cascade);
        }

        private void TileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileVertical);
        }

        private void TileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void ArrangeIconsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.ArrangeIcons);
        }

        private void CloseAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form childForm in MdiChildren)
            {
                childForm.Close();
            }
        }

        private void uSERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Registration RegForm = new Registration();
            RegForm.Show();
        }

        private void eXITToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pATIENTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Patient_Report Patient_Report = new Patient_Report();
            Patient_Report.Show();
        }

      
        private void tESTMASTERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MasterTest MasterTest = new MasterTest();
            MasterTest.Show();
        }

        private void uNITMASTERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UNIT_MASTER UNIT_MASTER = new UNIT_MASTER();
            UNIT_MASTER.Show();
        }

        private void mASTERTESTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MasterTest MasterTest = new MasterTest();
            MasterTest.Show();
        }

        private void mASTERSUBTESToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MasterSubTest MasterSubTest = new MasterSubTest();
            MasterSubTest.Show();
        }

        private void iNVESTIGATIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            INVESTIGATION INVESTIGATION = new INVESTIGATION();
            INVESTIGATION.Show();
        }

        private void sUBINVESTIGATIONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SubInvestigation SubInvestigation = new SubInvestigation();
            SubInvestigation.Show();
        }

        private void sIHEADERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SI_Header SI_Header = new SI_Header();
            SI_Header.Show();
        }

        private void rEPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            REPORT rpt = new REPORT();
            rpt.Show();
        }
    }
}
