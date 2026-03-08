
namespace Pathology
{
    partial class Registration
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.BTN_EXIT = new System.Windows.Forms.Button();
            this.Label5 = new System.Windows.Forms.Label();
            this.BTN_SAVE = new System.Windows.Forms.Button();
            this.BTN_REFRESH = new System.Windows.Forms.Button();
            this.GroupBox1 = new System.Windows.Forms.GroupBox();
            this.TXT_EMAIL = new System.Windows.Forms.TextBox();
            this.TXT_PHONE = new System.Windows.Forms.TextBox();
            this.Label7 = new System.Windows.Forms.Label();
            this.Label8 = new System.Windows.Forms.Label();
            this.TXT_USERID = new System.Windows.Forms.TextBox();
            this.CMB_USERTYPE = new System.Windows.Forms.ComboBox();
            this.TXT_USERNAME = new System.Windows.Forms.TextBox();
            this.Label4 = new System.Windows.Forms.Label();
            this.TXT_PASS = new System.Windows.Forms.TextBox();
            this.Label3 = new System.Windows.Forms.Label();
            this.Label1 = new System.Windows.Forms.Label();
            this.Label2 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.GroupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // BTN_EXIT
            // 
            this.BTN_EXIT.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_EXIT.Location = new System.Drawing.Point(475, 291);
            this.BTN_EXIT.Name = "BTN_EXIT";
            this.BTN_EXIT.Size = new System.Drawing.Size(128, 34);
            this.BTN_EXIT.TabIndex = 9;
            this.BTN_EXIT.Text = "EXIT";
            this.BTN_EXIT.UseVisualStyleBackColor = true;
            this.BTN_EXIT.Click += new System.EventHandler(this.BTN_EXIT_Click_1);
            // 
            // Label5
            // 
            this.Label5.AutoSize = true;
            this.Label5.Font = new System.Drawing.Font("Bookman Old Style", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.Label5.Location = new System.Drawing.Point(278, 13);
            this.Label5.Name = "Label5";
            this.Label5.Size = new System.Drawing.Size(232, 22);
            this.Label5.TabIndex = 22;
            this.Label5.Text = "USER REGISTRATION";
            // 
            // BTN_SAVE
            // 
            this.BTN_SAVE.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_SAVE.Location = new System.Drawing.Point(181, 291);
            this.BTN_SAVE.Name = "BTN_SAVE";
            this.BTN_SAVE.Size = new System.Drawing.Size(128, 34);
            this.BTN_SAVE.TabIndex = 7;
            this.BTN_SAVE.Text = "SAVE";
            this.BTN_SAVE.UseVisualStyleBackColor = true;
            this.BTN_SAVE.Click += new System.EventHandler(this.BTN_SAVE_Click);
            // 
            // BTN_REFRESH
            // 
            this.BTN_REFRESH.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTN_REFRESH.Location = new System.Drawing.Point(329, 291);
            this.BTN_REFRESH.Name = "BTN_REFRESH";
            this.BTN_REFRESH.Size = new System.Drawing.Size(128, 34);
            this.BTN_REFRESH.TabIndex = 8;
            this.BTN_REFRESH.Text = "REFRESH";
            this.BTN_REFRESH.UseVisualStyleBackColor = true;
            this.BTN_REFRESH.Click += new System.EventHandler(this.BTN_REFRESH_Click_1);
            // 
            // GroupBox1
            // 
            this.GroupBox1.Controls.Add(this.TXT_EMAIL);
            this.GroupBox1.Controls.Add(this.TXT_PHONE);
            this.GroupBox1.Controls.Add(this.Label7);
            this.GroupBox1.Controls.Add(this.Label8);
            this.GroupBox1.Controls.Add(this.TXT_USERID);
            this.GroupBox1.Controls.Add(this.CMB_USERTYPE);
            this.GroupBox1.Controls.Add(this.TXT_USERNAME);
            this.GroupBox1.Controls.Add(this.Label4);
            this.GroupBox1.Controls.Add(this.TXT_PASS);
            this.GroupBox1.Controls.Add(this.Label3);
            this.GroupBox1.Controls.Add(this.Label1);
            this.GroupBox1.Controls.Add(this.Label2);
            this.GroupBox1.Location = new System.Drawing.Point(36, 69);
            this.GroupBox1.Name = "GroupBox1";
            this.GroupBox1.Size = new System.Drawing.Size(708, 201);
            this.GroupBox1.TabIndex = 21;
            this.GroupBox1.TabStop = false;
            this.GroupBox1.Text = "IMAGE INFO";
            // 
            // TXT_EMAIL
            // 
            this.TXT_EMAIL.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXT_EMAIL.Location = new System.Drawing.Point(473, 84);
            this.TXT_EMAIL.MaxLength = 80;
            this.TXT_EMAIL.Name = "TXT_EMAIL";
            this.TXT_EMAIL.Size = new System.Drawing.Size(202, 26);
            this.TXT_EMAIL.TabIndex = 5;
            this.TXT_EMAIL.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TXT_EMAIL_KeyDown_1);
            // 
            // TXT_PHONE
            // 
            this.TXT_PHONE.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXT_PHONE.Location = new System.Drawing.Point(473, 124);
            this.TXT_PHONE.MaxLength = 13;
            this.TXT_PHONE.Name = "TXT_PHONE";
            this.TXT_PHONE.Size = new System.Drawing.Size(202, 26);
            this.TXT_PHONE.TabIndex = 6;
            this.TXT_PHONE.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TXT_PHONE_KeyDown_1);
            // 
            // Label7
            // 
            this.Label7.AutoSize = true;
            this.Label7.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label7.Location = new System.Drawing.Point(363, 128);
            this.Label7.Name = "Label7";
            this.Label7.Size = new System.Drawing.Size(98, 18);
            this.Label7.TabIndex = 15;
            this.Label7.Text = "PHONE NO.";
            // 
            // Label8
            // 
            this.Label8.AutoSize = true;
            this.Label8.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label8.Location = new System.Drawing.Point(363, 88);
            this.Label8.Name = "Label8";
            this.Label8.Size = new System.Drawing.Size(58, 18);
            this.Label8.TabIndex = 14;
            this.Label8.Text = "EMAIL";
            // 
            // TXT_USERID
            // 
            this.TXT_USERID.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXT_USERID.Location = new System.Drawing.Point(134, 42);
            this.TXT_USERID.MaxLength = 40;
            this.TXT_USERID.Name = "TXT_USERID";
            this.TXT_USERID.Size = new System.Drawing.Size(202, 26);
            this.TXT_USERID.TabIndex = 1;
            this.TXT_USERID.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TXT_USERID_KeyDown_1);
            // 
            // CMB_USERTYPE
            // 
            this.CMB_USERTYPE.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CMB_USERTYPE.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CMB_USERTYPE.FormattingEnabled = true;
            this.CMB_USERTYPE.Items.AddRange(new object[] {
            "ADMIN",
            "USER"});
            this.CMB_USERTYPE.Location = new System.Drawing.Point(473, 42);
            this.CMB_USERTYPE.Name = "CMB_USERTYPE";
            this.CMB_USERTYPE.Size = new System.Drawing.Size(202, 26);
            this.CMB_USERTYPE.TabIndex = 4;
            this.CMB_USERTYPE.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CMB_USERTYPE_KeyDown_1);
            // 
            // TXT_USERNAME
            // 
            this.TXT_USERNAME.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXT_USERNAME.Location = new System.Drawing.Point(134, 82);
            this.TXT_USERNAME.MaxLength = 45;
            this.TXT_USERNAME.Name = "TXT_USERNAME";
            this.TXT_USERNAME.Size = new System.Drawing.Size(202, 26);
            this.TXT_USERNAME.TabIndex = 2;
            this.TXT_USERNAME.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TXT_USERNAME_KeyDown_1);
            // 
            // Label4
            // 
            this.Label4.AutoSize = true;
            this.Label4.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label4.Location = new System.Drawing.Point(29, 128);
            this.Label4.Name = "Label4";
            this.Label4.Size = new System.Drawing.Size(88, 18);
            this.Label4.TabIndex = 10;
            this.Label4.Text = "USERPASS";
            // 
            // TXT_PASS
            // 
            this.TXT_PASS.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXT_PASS.Location = new System.Drawing.Point(134, 124);
            this.TXT_PASS.MaxLength = 150;
            this.TXT_PASS.Name = "TXT_PASS";
            this.TXT_PASS.Size = new System.Drawing.Size(202, 26);
            this.TXT_PASS.TabIndex = 3;
            this.TXT_PASS.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TXT_PASS_KeyDown_1);
            // 
            // Label3
            // 
            this.Label3.AutoSize = true;
            this.Label3.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label3.Location = new System.Drawing.Point(29, 86);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(98, 18);
            this.Label3.TabIndex = 9;
            this.Label3.Text = "USER NAME";
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label1.Location = new System.Drawing.Point(363, 46);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(98, 18);
            this.Label1.TabIndex = 7;
            this.Label1.Text = "USER TYPE";
            // 
            // Label2
            // 
            this.Label2.AutoSize = true;
            this.Label2.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label2.Location = new System.Drawing.Point(29, 46);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(78, 18);
            this.Label2.TabIndex = 8;
            this.Label2.Text = "USER ID";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Lavender;
            this.dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridView1.Location = new System.Drawing.Point(70, 352);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.Size = new System.Drawing.Size(641, 154);
            this.dataGridView1.TabIndex = 60;
            // 
            // Registration
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(780, 561);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.BTN_EXIT);
            this.Controls.Add(this.Label5);
            this.Controls.Add(this.BTN_SAVE);
            this.Controls.Add(this.BTN_REFRESH);
            this.Controls.Add(this.GroupBox1);
            this.Name = "Registration";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Registration";
            this.Load += new System.EventHandler(this.Registration_Load);
            this.GroupBox1.ResumeLayout(false);
            this.GroupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.Button BTN_EXIT;
        internal System.Windows.Forms.Label Label5;
        internal System.Windows.Forms.Button BTN_SAVE;
        internal System.Windows.Forms.Button BTN_REFRESH;
        internal System.Windows.Forms.GroupBox GroupBox1;
        internal System.Windows.Forms.TextBox TXT_EMAIL;
        internal System.Windows.Forms.TextBox TXT_PHONE;
        internal System.Windows.Forms.Label Label7;
        internal System.Windows.Forms.Label Label8;
        internal System.Windows.Forms.TextBox TXT_USERID;
        internal System.Windows.Forms.ComboBox CMB_USERTYPE;
        internal System.Windows.Forms.TextBox TXT_USERNAME;
        internal System.Windows.Forms.Label Label4;
        internal System.Windows.Forms.TextBox TXT_PASS;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.Label Label2;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}