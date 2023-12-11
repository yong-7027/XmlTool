namespace XmlTool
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.lblAssemblyName = new System.Windows.Forms.Label();
            this.aseemblyName = new System.Windows.Forms.TextBox();
            this.processName = new System.Windows.Forms.TextBox();
            this.lblProcessName = new System.Windows.Forms.Label();
            this.batchStatusList = new System.Windows.Forms.ComboBox();
            this.lblBatchStatus = new System.Windows.Forms.Label();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.lblName = new System.Windows.Forms.Label();
            this.name = new System.Windows.Forms.TextBox();
            this.lblDesc = new System.Windows.Forms.Label();
            this.desc = new System.Windows.Forms.RichTextBox();
            this.ActivationDate = new System.Windows.Forms.DateTimePicker();
            this.lblActivationDate = new System.Windows.Forms.Label();
            this.lblQtyEnforce = new System.Windows.Forms.Label();
            this.qtyEnforce = new System.Windows.Forms.ComboBox();
            this.lblQty = new System.Windows.Forms.Label();
            this.qty = new System.Windows.Forms.NumericUpDown();
            this.btncancel = new System.Windows.Forms.Button();
            this.lblActivationTime = new System.Windows.Forms.Label();
            this.lblHour = new System.Windows.Forms.Label();
            this.lblMinute = new System.Windows.Forms.Label();
            this.hour = new System.Windows.Forms.NumericUpDown();
            this.minute = new System.Windows.Forms.NumericUpDown();
            this.lblSecond = new System.Windows.Forms.Label();
            this.second = new System.Windows.Forms.NumericUpDown();
            this.btnClear = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.qty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.hour)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.minute)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.second)).BeginInit();
            this.SuspendLayout();
            // 
            // lblAssemblyName
            // 
            this.lblAssemblyName.AutoSize = true;
            this.lblAssemblyName.Location = new System.Drawing.Point(13, 19);
            this.lblAssemblyName.Name = "lblAssemblyName";
            this.lblAssemblyName.Size = new System.Drawing.Size(88, 13);
            this.lblAssemblyName.TabIndex = 0;
            this.lblAssemblyName.Text = "Assembly Name :";
            this.lblAssemblyName.Click += new System.EventHandler(this.lblAssemblyName_Click);
            // 
            // aseemblyName
            // 
            this.aseemblyName.Cursor = System.Windows.Forms.Cursors.WaitCursor;
            this.aseemblyName.Location = new System.Drawing.Point(133, 16);
            this.aseemblyName.Name = "aseemblyName";
            this.aseemblyName.Size = new System.Drawing.Size(100, 20);
            this.aseemblyName.TabIndex = 1;
            this.aseemblyName.UseWaitCursor = true;
            this.aseemblyName.TextChanged += new System.EventHandler(this.aseemblyName_TextChanged);
            // 
            // processName
            // 
            this.processName.Location = new System.Drawing.Point(133, 51);
            this.processName.Name = "processName";
            this.processName.Size = new System.Drawing.Size(100, 20);
            this.processName.TabIndex = 7;
            this.processName.TextChanged += new System.EventHandler(this.processName_TextChanged);
            // 
            // lblProcessName
            // 
            this.lblProcessName.AutoSize = true;
            this.lblProcessName.Location = new System.Drawing.Point(12, 54);
            this.lblProcessName.Name = "lblProcessName";
            this.lblProcessName.Size = new System.Drawing.Size(85, 13);
            this.lblProcessName.TabIndex = 6;
            this.lblProcessName.Text = "Process Name : ";
            this.lblProcessName.Click += new System.EventHandler(this.lblProcessName_Click);
            // 
            // batchStatusList
            // 
            this.batchStatusList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.batchStatusList.FormattingEnabled = true;
            this.batchStatusList.Items.AddRange(new object[] {
            "Unscheduled",
            "Pending",
            "Activated"});
            this.batchStatusList.Location = new System.Drawing.Point(133, 87);
            this.batchStatusList.Name = "batchStatusList";
            this.batchStatusList.Size = new System.Drawing.Size(120, 21);
            this.batchStatusList.TabIndex = 9;
            this.batchStatusList.SelectedIndexChanged += new System.EventHandler(this.batchStatusList_SelectedIndexChanged);
            // 
            // lblBatchStatus
            // 
            this.lblBatchStatus.AutoSize = true;
            this.lblBatchStatus.Location = new System.Drawing.Point(12, 90);
            this.lblBatchStatus.Name = "lblBatchStatus";
            this.lblBatchStatus.Size = new System.Drawing.Size(77, 13);
            this.lblBatchStatus.TabIndex = 10;
            this.lblBatchStatus.Text = "Batch Status : ";
            this.lblBatchStatus.Click += new System.EventHandler(this.lblBatchStatus_Click_1);
            // 
            // btnGenerate
            // 
            this.btnGenerate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGenerate.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnGenerate.Location = new System.Drawing.Point(344, 403);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(100, 23);
            this.btnGenerate.TabIndex = 11;
            this.btnGenerate.Text = "Generate XML file";
            this.btnGenerate.UseVisualStyleBackColor = true;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(12, 118);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(44, 13);
            this.lblName.TabIndex = 12;
            this.lblName.Text = "Name : ";
            this.lblName.Click += new System.EventHandler(this.lblName_Click);
            // 
            // name
            // 
            this.name.Location = new System.Drawing.Point(133, 115);
            this.name.Name = "name";
            this.name.Size = new System.Drawing.Size(326, 20);
            this.name.TabIndex = 13;
            this.name.TextChanged += new System.EventHandler(this.name_TextChanged);
            // 
            // lblDesc
            // 
            this.lblDesc.AutoSize = true;
            this.lblDesc.Location = new System.Drawing.Point(12, 148);
            this.lblDesc.Name = "lblDesc";
            this.lblDesc.Size = new System.Drawing.Size(66, 13);
            this.lblDesc.TabIndex = 14;
            this.lblDesc.Text = "Description :";
            this.lblDesc.Click += new System.EventHandler(this.lblDesc_Click);
            // 
            // desc
            // 
            this.desc.Location = new System.Drawing.Point(133, 145);
            this.desc.Name = "desc";
            this.desc.Size = new System.Drawing.Size(326, 93);
            this.desc.TabIndex = 15;
            this.desc.Text = "";
            this.desc.TextChanged += new System.EventHandler(this.desc_TextChanged);
            // 
            // ActivationDate
            // 
            this.ActivationDate.CustomFormat = "";
            this.ActivationDate.Location = new System.Drawing.Point(133, 260);
            this.ActivationDate.Name = "ActivationDate";
            this.ActivationDate.Size = new System.Drawing.Size(198, 20);
            this.ActivationDate.TabIndex = 16;
            this.ActivationDate.ValueChanged += new System.EventHandler(this.ActivationDate_ValueChanged);
            // 
            // lblActivationDate
            // 
            this.lblActivationDate.AutoSize = true;
            this.lblActivationDate.Location = new System.Drawing.Point(13, 266);
            this.lblActivationDate.Name = "lblActivationDate";
            this.lblActivationDate.Size = new System.Drawing.Size(86, 13);
            this.lblActivationDate.TabIndex = 17;
            this.lblActivationDate.Text = "Activation Date :";
            this.lblActivationDate.Click += new System.EventHandler(this.lblActivationDate_Click);
            // 
            // lblQtyEnforce
            // 
            this.lblQtyEnforce.AutoSize = true;
            this.lblQtyEnforce.Location = new System.Drawing.Point(12, 328);
            this.lblQtyEnforce.Name = "lblQtyEnforce";
            this.lblQtyEnforce.Size = new System.Drawing.Size(115, 13);
            this.lblQtyEnforce.TabIndex = 19;
            this.lblQtyEnforce.Text = "Quantity Enforcement :";
            this.lblQtyEnforce.Click += new System.EventHandler(this.lblQtyEnforce_Click);
            // 
            // qtyEnforce
            // 
            this.qtyEnforce.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.qtyEnforce.FormattingEnabled = true;
            this.qtyEnforce.Items.AddRange(new object[] {
            "Continuous",
            "None",
            "Warning",
            "Error"});
            this.qtyEnforce.Location = new System.Drawing.Point(133, 325);
            this.qtyEnforce.Name = "qtyEnforce";
            this.qtyEnforce.Size = new System.Drawing.Size(121, 21);
            this.qtyEnforce.TabIndex = 18;
            this.qtyEnforce.SelectedIndexChanged += new System.EventHandler(this.qtyEnforce_SelectedIndexChanged_1);
            // 
            // lblQty
            // 
            this.lblQty.AutoSize = true;
            this.lblQty.Location = new System.Drawing.Point(13, 360);
            this.lblQty.Name = "lblQty";
            this.lblQty.Size = new System.Drawing.Size(52, 13);
            this.lblQty.TabIndex = 20;
            this.lblQty.Text = "Quantity :";
            this.lblQty.Click += new System.EventHandler(this.lblQty_Click);
            // 
            // qty
            // 
            this.qty.Location = new System.Drawing.Point(133, 358);
            this.qty.Maximum = new decimal(new int[] {
            1316134911,
            2328,
            0,
            0});
            this.qty.Name = "qty";
            this.qty.Size = new System.Drawing.Size(120, 20);
            this.qty.TabIndex = 21;
            this.qty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.qty.ValueChanged += new System.EventHandler(this.qty_ValueChanged);
            // 
            // btncancel
            // 
            this.btncancel.BackColor = System.Drawing.Color.LightGray;
            this.btncancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btncancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btncancel.Location = new System.Drawing.Point(462, 403);
            this.btncancel.Name = "btncancel";
            this.btncancel.Size = new System.Drawing.Size(75, 23);
            this.btncancel.TabIndex = 22;
            this.btncancel.Text = "Cancel";
            this.btncancel.UseVisualStyleBackColor = false;
            this.btncancel.Click += new System.EventHandler(this.btncancel_Click);
            // 
            // lblActivationTime
            // 
            this.lblActivationTime.AutoSize = true;
            this.lblActivationTime.Location = new System.Drawing.Point(12, 295);
            this.lblActivationTime.Name = "lblActivationTime";
            this.lblActivationTime.Size = new System.Drawing.Size(86, 13);
            this.lblActivationTime.TabIndex = 23;
            this.lblActivationTime.Text = "Activation Time :";
            // 
            // lblHour
            // 
            this.lblHour.AutoSize = true;
            this.lblHour.Location = new System.Drawing.Point(130, 295);
            this.lblHour.Name = "lblHour";
            this.lblHour.Size = new System.Drawing.Size(36, 13);
            this.lblHour.TabIndex = 24;
            this.lblHour.Text = "Hour :";
            this.lblHour.Click += new System.EventHandler(this.lblHour_Click);
            // 
            // lblMinute
            // 
            this.lblMinute.AutoSize = true;
            this.lblMinute.Location = new System.Drawing.Point(219, 295);
            this.lblMinute.Name = "lblMinute";
            this.lblMinute.Size = new System.Drawing.Size(45, 13);
            this.lblMinute.TabIndex = 25;
            this.lblMinute.Text = "Minute :";
            this.lblMinute.Click += new System.EventHandler(this.lblMinute_Click);
            // 
            // hour
            // 
            this.hour.Location = new System.Drawing.Point(172, 293);
            this.hour.Maximum = new decimal(new int[] {
            23,
            0,
            0,
            0});
            this.hour.Name = "hour";
            this.hour.Size = new System.Drawing.Size(41, 20);
            this.hour.TabIndex = 26;
            this.hour.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.hour.ValueChanged += new System.EventHandler(this.hour_ValueChanged);
            // 
            // minute
            // 
            this.minute.Location = new System.Drawing.Point(270, 293);
            this.minute.Maximum = new decimal(new int[] {
            59,
            0,
            0,
            0});
            this.minute.Name = "minute";
            this.minute.Size = new System.Drawing.Size(41, 20);
            this.minute.TabIndex = 27;
            this.minute.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.minute.ValueChanged += new System.EventHandler(this.minute_ValueChanged);
            // 
            // lblSecond
            // 
            this.lblSecond.AutoSize = true;
            this.lblSecond.Location = new System.Drawing.Point(317, 295);
            this.lblSecond.Name = "lblSecond";
            this.lblSecond.Size = new System.Drawing.Size(50, 13);
            this.lblSecond.TabIndex = 28;
            this.lblSecond.Text = "Second :";
            this.lblSecond.Click += new System.EventHandler(this.lblSecond_Click);
            // 
            // second
            // 
            this.second.Location = new System.Drawing.Point(373, 293);
            this.second.Maximum = new decimal(new int[] {
            59,
            0,
            0,
            0});
            this.second.Name = "second";
            this.second.Size = new System.Drawing.Size(41, 20);
            this.second.TabIndex = 29;
            this.second.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // btnClear
            // 
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.Location = new System.Drawing.Point(16, 403);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 23);
            this.btnClear.TabIndex = 30;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.ClientSize = new System.Drawing.Size(577, 464);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.second);
            this.Controls.Add(this.lblSecond);
            this.Controls.Add(this.minute);
            this.Controls.Add(this.hour);
            this.Controls.Add(this.lblMinute);
            this.Controls.Add(this.lblHour);
            this.Controls.Add(this.lblActivationTime);
            this.Controls.Add(this.btncancel);
            this.Controls.Add(this.qty);
            this.Controls.Add(this.lblQty);
            this.Controls.Add(this.lblQtyEnforce);
            this.Controls.Add(this.qtyEnforce);
            this.Controls.Add(this.lblActivationDate);
            this.Controls.Add(this.ActivationDate);
            this.Controls.Add(this.desc);
            this.Controls.Add(this.lblDesc);
            this.Controls.Add(this.name);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.btnGenerate);
            this.Controls.Add(this.lblBatchStatus);
            this.Controls.Add(this.batchStatusList);
            this.Controls.Add(this.processName);
            this.Controls.Add(this.lblProcessName);
            this.Controls.Add(this.aseemblyName);
            this.Controls.Add(this.lblAssemblyName);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "XML Generator";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.qty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.hour)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.minute)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.second)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblAssemblyName;
        private System.Windows.Forms.TextBox aseemblyName;
        private System.Windows.Forms.TextBox processName;
        private System.Windows.Forms.Label lblProcessName;
        private System.Windows.Forms.ComboBox batchStatusList;
        private System.Windows.Forms.Label lblBatchStatus;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox name;
        private System.Windows.Forms.Label lblDesc;
        private System.Windows.Forms.RichTextBox desc;
        private System.Windows.Forms.DateTimePicker ActivationDate;
        private System.Windows.Forms.Label lblActivationDate;
        private System.Windows.Forms.Label lblQtyEnforce;
        private System.Windows.Forms.ComboBox qtyEnforce;
        private System.Windows.Forms.Label lblQty;
        private System.Windows.Forms.NumericUpDown qty;
        private System.Windows.Forms.Button btncancel;
        private System.Windows.Forms.Label lblActivationTime;
        private System.Windows.Forms.Label lblHour;
        private System.Windows.Forms.Label lblMinute;
        private System.Windows.Forms.NumericUpDown hour;
        private System.Windows.Forms.NumericUpDown minute;
        private System.Windows.Forms.Label lblSecond;
        private System.Windows.Forms.NumericUpDown second;
        private System.Windows.Forms.Button btnClear;
    }
}

