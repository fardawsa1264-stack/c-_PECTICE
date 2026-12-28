namespace assment_account_banks_system
{
    partial class Form1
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lID = new System.Windows.Forms.Label();
            this.ldepo = new System.Windows.Forms.Label();
            this.lname = new System.Windows.Forms.Label();
            this.ldata = new System.Windows.Forms.Label();
            this.txtAccountID = new System.Windows.Forms.TextBox();
            this.txtdeposit = new System.Windows.Forms.TextBox();
            this.txtAccountName = new System.Windows.Forms.TextBox();
            this.txtDatacreate = new System.Windows.Forms.TextBox();
            this.bloadrecord = new System.Windows.Forms.Button();
            this.bsave = new System.Windows.Forms.Button();
            this.bupdate = new System.Windows.Forms.Button();
            this.bdelet = new System.Windows.Forms.Button();
            this.bclear = new System.Windows.Forms.Button();
            this.btotalcount = new System.Windows.Forms.Button();
            this.accounrrecord = new System.Windows.Forms.GroupBox();
            this.dvgAccount = new System.Windows.Forms.DataGridView();
            this.lta = new System.Windows.Forms.Label();
            this.Totalcount = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.accounrrecord.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dvgAccount)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btotalcount);
            this.groupBox1.Controls.Add(this.bclear);
            this.groupBox1.Controls.Add(this.bdelet);
            this.groupBox1.Controls.Add(this.bupdate);
            this.groupBox1.Controls.Add(this.bsave);
            this.groupBox1.Controls.Add(this.bloadrecord);
            this.groupBox1.Controls.Add(this.txtDatacreate);
            this.groupBox1.Controls.Add(this.txtAccountName);
            this.groupBox1.Controls.Add(this.txtdeposit);
            this.groupBox1.Controls.Add(this.txtAccountID);
            this.groupBox1.Controls.Add(this.ldata);
            this.groupBox1.Controls.Add(this.lname);
            this.groupBox1.Controls.Add(this.ldepo);
            this.groupBox1.Controls.Add(this.lID);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(12, 90);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(896, 250);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Account Information";
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Blue;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label1.Location = new System.Drawing.Point(1, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(907, 68);
            this.label1.TabIndex = 1;
            this.label1.Text = "Bank Accoun Managment System";
            // 
            // lID
            // 
            this.lID.Location = new System.Drawing.Point(44, 34);
            this.lID.Name = "lID";
            this.lID.Size = new System.Drawing.Size(146, 25);
            this.lID.TabIndex = 0;
            this.lID.Text = "Account ID:";
            // 
            // ldepo
            // 
            this.ldepo.Location = new System.Drawing.Point(44, 88);
            this.ldepo.Name = "ldepo";
            this.ldepo.Size = new System.Drawing.Size(146, 25);
            this.ldepo.TabIndex = 1;
            this.ldepo.Text = "Deposit:";
            // 
            // lname
            // 
            this.lname.Location = new System.Drawing.Point(470, 34);
            this.lname.Name = "lname";
            this.lname.Size = new System.Drawing.Size(146, 25);
            this.lname.TabIndex = 2;
            this.lname.Text = "Account Name:";
            // 
            // ldata
            // 
            this.ldata.Location = new System.Drawing.Point(470, 88);
            this.ldata.Name = "ldata";
            this.ldata.Size = new System.Drawing.Size(146, 25);
            this.ldata.TabIndex = 3;
            this.ldata.Text = "Data Create:";
            // 
            // txtAccountID
            // 
            this.txtAccountID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAccountID.Location = new System.Drawing.Point(170, 34);
            this.txtAccountID.Name = "txtAccountID";
            this.txtAccountID.Size = new System.Drawing.Size(165, 28);
            this.txtAccountID.TabIndex = 4;
            this.txtAccountID.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // txtdeposit
            // 
            this.txtdeposit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtdeposit.Location = new System.Drawing.Point(170, 88);
            this.txtdeposit.Name = "txtdeposit";
            this.txtdeposit.Size = new System.Drawing.Size(165, 28);
            this.txtdeposit.TabIndex = 5;
            // 
            // txtAccountName
            // 
            this.txtAccountName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAccountName.Location = new System.Drawing.Point(622, 34);
            this.txtAccountName.Name = "txtAccountName";
            this.txtAccountName.Size = new System.Drawing.Size(165, 28);
            this.txtAccountName.TabIndex = 6;
            // 
            // txtDatacreate
            // 
            this.txtDatacreate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDatacreate.Location = new System.Drawing.Point(622, 88);
            this.txtDatacreate.Name = "txtDatacreate";
            this.txtDatacreate.Size = new System.Drawing.Size(165, 28);
            this.txtDatacreate.TabIndex = 7;
            // 
            // bloadrecord
            // 
            this.bloadrecord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.bloadrecord.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.bloadrecord.Location = new System.Drawing.Point(19, 177);
            this.bloadrecord.Name = "bloadrecord";
            this.bloadrecord.Size = new System.Drawing.Size(171, 54);
            this.bloadrecord.TabIndex = 8;
            this.bloadrecord.Text = "Load Records";
            this.bloadrecord.UseVisualStyleBackColor = false;
            this.bloadrecord.Click += new System.EventHandler(this.bloadrecord_Click);
            // 
            // bsave
            // 
            this.bsave.BackColor = System.Drawing.Color.Lime;
            this.bsave.ForeColor = System.Drawing.Color.Transparent;
            this.bsave.Location = new System.Drawing.Point(220, 177);
            this.bsave.Name = "bsave";
            this.bsave.Size = new System.Drawing.Size(95, 54);
            this.bsave.TabIndex = 9;
            this.bsave.Text = "Save";
            this.bsave.UseVisualStyleBackColor = false;
            this.bsave.Click += new System.EventHandler(this.bsave_Click);
            // 
            // bupdate
            // 
            this.bupdate.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.bupdate.Location = new System.Drawing.Point(321, 177);
            this.bupdate.Name = "bupdate";
            this.bupdate.Size = new System.Drawing.Size(120, 54);
            this.bupdate.TabIndex = 10;
            this.bupdate.Text = "Update";
            this.bupdate.UseVisualStyleBackColor = false;
            this.bupdate.Click += new System.EventHandler(this.bupdate_Click);
            // 
            // bdelet
            // 
            this.bdelet.BackColor = System.Drawing.Color.Red;
            this.bdelet.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.bdelet.Location = new System.Drawing.Point(447, 177);
            this.bdelet.Name = "bdelet";
            this.bdelet.Size = new System.Drawing.Size(103, 54);
            this.bdelet.TabIndex = 11;
            this.bdelet.Text = "Delet";
            this.bdelet.UseVisualStyleBackColor = false;
            this.bdelet.Click += new System.EventHandler(this.bdelet_Click);
            // 
            // bclear
            // 
            this.bclear.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.bclear.ForeColor = System.Drawing.SystemColors.Control;
            this.bclear.Location = new System.Drawing.Point(556, 185);
            this.bclear.Name = "bclear";
            this.bclear.Size = new System.Drawing.Size(118, 46);
            this.bclear.TabIndex = 12;
            this.bclear.Text = "Clear";
            this.bclear.UseVisualStyleBackColor = false;
            this.bclear.Click += new System.EventHandler(this.bclear_Click);
            // 
            // btotalcount
            // 
            this.btotalcount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btotalcount.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btotalcount.Location = new System.Drawing.Point(680, 185);
            this.btotalcount.Name = "btotalcount";
            this.btotalcount.Size = new System.Drawing.Size(129, 46);
            this.btotalcount.TabIndex = 13;
            this.btotalcount.Text = "Total Count";
            this.btotalcount.UseVisualStyleBackColor = false;
            this.btotalcount.Click += new System.EventHandler(this.btotalcount_Click);
            // 
            // accounrrecord
            // 
            this.accounrrecord.Controls.Add(this.dvgAccount);
            this.accounrrecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.accounrrecord.Location = new System.Drawing.Point(12, 375);
            this.accounrrecord.Name = "accounrrecord";
            this.accounrrecord.Size = new System.Drawing.Size(913, 262);
            this.accounrrecord.TabIndex = 2;
            this.accounrrecord.TabStop = false;
            this.accounrrecord.Text = "Acount Record";
            this.accounrrecord.Enter += new System.EventHandler(this.groupBox2_Enter);
            // 
            // dvgAccount
            // 
            this.dvgAccount.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dvgAccount.Location = new System.Drawing.Point(6, 25);
            this.dvgAccount.Name = "dvgAccount";
            this.dvgAccount.RowHeadersWidth = 62;
            this.dvgAccount.RowTemplate.Height = 28;
            this.dvgAccount.Size = new System.Drawing.Size(901, 231);
            this.dvgAccount.TabIndex = 0;
            // 
            // lta
            // 
            this.lta.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lta.Location = new System.Drawing.Point(634, 343);
            this.lta.Name = "lta";
            this.lta.Size = new System.Drawing.Size(141, 29);
            this.lta.TabIndex = 3;
            this.lta.Text = "Total Count";
            // 
            // Totalcount
            // 
            this.Totalcount.BackColor = System.Drawing.SystemColors.ControlDark;
            this.Totalcount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Totalcount.Location = new System.Drawing.Point(742, 342);
            this.Totalcount.Name = "Totalcount";
            this.Totalcount.Size = new System.Drawing.Size(177, 30);
            this.Totalcount.TabIndex = 4;
            this.Totalcount.Click += new System.EventHandler(this.Totalcount_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1317, 649);
            this.Controls.Add(this.Totalcount);
            this.Controls.Add(this.lta);
            this.Controls.Add(this.accounrrecord);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.accounrrecord.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dvgAccount)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btotalcount;
        private System.Windows.Forms.Button bclear;
        private System.Windows.Forms.Button bdelet;
        private System.Windows.Forms.Button bupdate;
        private System.Windows.Forms.Button bsave;
        private System.Windows.Forms.Button bloadrecord;
        private System.Windows.Forms.TextBox txtDatacreate;
        private System.Windows.Forms.TextBox txtAccountName;
        private System.Windows.Forms.TextBox txtdeposit;
        private System.Windows.Forms.TextBox txtAccountID;
        private System.Windows.Forms.Label ldata;
        private System.Windows.Forms.Label lname;
        private System.Windows.Forms.Label ldepo;
        private System.Windows.Forms.Label lID;
        private System.Windows.Forms.GroupBox accounrrecord;
        private System.Windows.Forms.DataGridView dvgAccount;
        private System.Windows.Forms.Label lta;
        private System.Windows.Forms.Label Totalcount;
    }
}

