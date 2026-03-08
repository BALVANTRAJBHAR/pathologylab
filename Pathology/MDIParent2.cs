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
    public partial class MDIParent2 : Form
    {
        private int childFormNumber = 0;
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["PatientDB"].ConnectionString;
        private Timer statusTimer;

        public MDIParent2()
        {
            InitializeComponent();
        }

        private void MDIParent2_Load(object sender, EventArgs e)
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
                : ("📍 Location : " + location);

            string temp = string.IsNullOrWhiteSpace(Module1.TEMPERATURE) ? "N/A" : Module1.TEMPERATURE;
            lblTemperature.Text = (lblTemperature.Image != null)
                ? temp
                : ("🌡️ " + temp);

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
            //toolStrip.Visible = toolBarToolStripMenuItem.Checked;
        }

        private void StatusBarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //statusStrip.Visible = statusBarToolStripMenuItem.Checked;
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

        private void eXITToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pATIENTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Patient_Report Patient_Report = new Patient_Report();
            Patient_Report.Show();
        }

        private void rEPORTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            REPORT rpt = new REPORT();
            rpt.Show();
        }
    }
}
