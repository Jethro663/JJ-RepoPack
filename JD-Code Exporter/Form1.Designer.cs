namespace JD_Code_Exporter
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
            this.btnBrowseFolder = new System.Windows.Forms.Button();
            this.txtFolderPath = new System.Windows.Forms.TextBox();
            this.btnExport = new System.Windows.Forms.Button();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.lblStatus = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.chkCsharp = new System.Windows.Forms.CheckBox();
            this.chkTsx = new System.Windows.Forms.CheckBox();
            this.chkTs = new System.Windows.Forms.CheckBox();
            this.chkJson = new System.Windows.Forms.CheckBox();
            this.chkHtml = new System.Windows.Forms.CheckBox();
            this.chkCss = new System.Windows.Forms.CheckBox();
            this.chkJsx = new System.Windows.Forms.CheckBox();
            this.chkJs = new System.Windows.Forms.CheckBox();
            this.chkJava = new System.Windows.Forms.CheckBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.chkNodeModules = new System.Windows.Forms.CheckBox();
            this.radioDocx = new System.Windows.Forms.RadioButton();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbExportMode = new System.Windows.Forms.ComboBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lblExportModeDesc = new System.Windows.Forms.Label();
            this.chkPython = new System.Windows.Forms.CheckBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnBrowseFolder
            // 
            this.btnBrowseFolder.Location = new System.Drawing.Point(12, 35);
            this.btnBrowseFolder.Name = "btnBrowseFolder";
            this.btnBrowseFolder.Size = new System.Drawing.Size(120, 30);
            this.btnBrowseFolder.TabIndex = 0;
            this.btnBrowseFolder.Text = "Browse Folder...";
            this.btnBrowseFolder.UseVisualStyleBackColor = true;
            this.btnBrowseFolder.Click += new System.EventHandler(this.btnBrowseFolder_Click);
            // 
            // txtFolderPath
            // 
            this.txtFolderPath.Location = new System.Drawing.Point(138, 38);
            this.txtFolderPath.Name = "txtFolderPath";
            this.txtFolderPath.ReadOnly = true;
            this.txtFolderPath.Size = new System.Drawing.Size(550, 22);
            this.txtFolderPath.TabIndex = 1;
            this.txtFolderPath.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // btnExport
            // 
            this.btnExport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.Location = new System.Drawing.Point(12, 450);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(676, 45);
            this.btnExport.TabIndex = 2;
            this.btnExport.Text = "🚀 EXPORT TO AI-READY FORMAT";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // progressBar
            // 
            this.progressBar.Location = new System.Drawing.Point(12, 501);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(676, 23);
            this.progressBar.TabIndex = 3;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblStatus.Location = new System.Drawing.Point(12, 527);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(220, 20);
            this.lblStatus.TabIndex = 4;
            this.lblStatus.Text = "Ready - Select a folder to begin";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.chkPython);
            this.groupBox1.Controls.Add(this.chkCsharp);
            this.groupBox1.Controls.Add(this.chkTsx);
            this.groupBox1.Controls.Add(this.chkTs);
            this.groupBox1.Controls.Add(this.chkJson);
            this.groupBox1.Controls.Add(this.chkHtml);
            this.groupBox1.Controls.Add(this.chkCss);
            this.groupBox1.Controls.Add(this.chkJsx);
            this.groupBox1.Controls.Add(this.chkJs);
            this.groupBox1.Controls.Add(this.chkJava);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.groupBox1.Location = new System.Drawing.Point(12, 80);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(330, 180);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "File Types to Include";
            // 
            // chkCsharp
            // 
            this.chkCsharp.AutoSize = true;
            this.chkCsharp.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkCsharp.Location = new System.Drawing.Point(180, 120);
            this.chkCsharp.Name = "chkCsharp";
            this.chkCsharp.Size = new System.Drawing.Size(79, 24);
            this.chkCsharp.TabIndex = 8;
            this.chkCsharp.Text = ".cs (C#)";
            this.chkCsharp.UseVisualStyleBackColor = true;
            this.chkCsharp.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged_3);
            // 
            // chkTsx
            // 
            this.chkTsx.AutoSize = true;
            this.chkTsx.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkTsx.Location = new System.Drawing.Point(180, 60);
            this.chkTsx.Name = "chkTsx";
            this.chkTsx.Size = new System.Drawing.Size(135, 24);
            this.chkTsx.TabIndex = 7;
            this.chkTsx.Text = ".tsx (TypeScript)";
            this.chkTsx.UseVisualStyleBackColor = true;
            // 
            // chkTs
            // 
            this.chkTs.AutoSize = true;
            this.chkTs.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkTs.Location = new System.Drawing.Point(180, 30);
            this.chkTs.Name = "chkTs";
            this.chkTs.Size = new System.Drawing.Size(128, 24);
            this.chkTs.TabIndex = 6;
            this.chkTs.Text = ".ts (TypeScript)";
            this.chkTs.UseVisualStyleBackColor = true;
            // 
            // chkJson
            // 
            this.chkJson.AutoSize = true;
            this.chkJson.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkJson.Location = new System.Drawing.Point(15, 150);
            this.chkJson.Name = "chkJson";
            this.chkJson.Size = new System.Drawing.Size(107, 24);
            this.chkJson.TabIndex = 5;
            this.chkJson.Text = ".json (Data)";
            this.chkJson.UseVisualStyleBackColor = true;
            // 
            // chkHtml
            // 
            this.chkHtml.AutoSize = true;
            this.chkHtml.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkHtml.Location = new System.Drawing.Point(15, 120);
            this.chkHtml.Name = "chkHtml";
            this.chkHtml.Size = new System.Drawing.Size(116, 24);
            this.chkHtml.TabIndex = 4;
            this.chkHtml.Text = ".html (Pages)";
            this.chkHtml.UseVisualStyleBackColor = true;
            // 
            // chkCss
            // 
            this.chkCss.AutoSize = true;
            this.chkCss.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkCss.Location = new System.Drawing.Point(15, 90);
            this.chkCss.Name = "chkCss";
            this.chkCss.Size = new System.Drawing.Size(105, 24);
            this.chkCss.TabIndex = 3;
            this.chkCss.Text = ".css (Styles)";
            this.chkCss.UseVisualStyleBackColor = true;
            // 
            // chkJsx
            // 
            this.chkJsx.AutoSize = true;
            this.chkJsx.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkJsx.Location = new System.Drawing.Point(15, 60);
            this.chkJsx.Name = "chkJsx";
            this.chkJsx.Size = new System.Drawing.Size(102, 24);
            this.chkJsx.TabIndex = 2;
            this.chkJsx.Text = ".jsx (React)";
            this.chkJsx.UseVisualStyleBackColor = true;
            // 
            // chkJs
            // 
            this.chkJs.AutoSize = true;
            this.chkJs.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkJs.Location = new System.Drawing.Point(15, 30);
            this.chkJs.Name = "chkJs";
            this.chkJs.Size = new System.Drawing.Size(124, 24);
            this.chkJs.TabIndex = 1;
            this.chkJs.Text = ".js (JavaScript)";
            this.chkJs.UseVisualStyleBackColor = true;
            this.chkJs.CheckedChanged += new System.EventHandler(this.chkJava_CheckedChanged);
            // 
            // chkJava
            // 
            this.chkJava.AutoSize = true;
            this.chkJava.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkJava.Location = new System.Drawing.Point(180, 90);
            this.chkJava.Name = "chkJava";
            this.chkJava.Size = new System.Drawing.Size(103, 24);
            this.chkJava.TabIndex = 0;
            this.chkJava.Text = ".java (Java)";
            this.chkJava.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.chkNodeModules);
            this.groupBox2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.groupBox2.Location = new System.Drawing.Point(358, 80);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(330, 80);
            this.groupBox2.TabIndex = 6;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Filters";
            // 
            // chkNodeModules
            // 
            this.chkNodeModules.AutoSize = true;
            this.chkNodeModules.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkNodeModules.Location = new System.Drawing.Point(15, 30);
            this.chkNodeModules.Name = "chkNodeModules";
            this.chkNodeModules.Size = new System.Drawing.Size(227, 24);
            this.chkNodeModules.TabIndex = 0;
            this.chkNodeModules.Text = "Exclude node_modules folder";
            this.chkNodeModules.UseVisualStyleBackColor = true;
            this.chkNodeModules.CheckedChanged += new System.EventHandler(this.chkNodeModules_CheckedChanged);
            // 
            // radioDocx
            // 
            this.radioDocx.AutoSize = true;
            this.radioDocx.Location = new System.Drawing.Point(245, 267);
            this.radioDocx.Name = "radioDocx";
            this.radioDocx.Size = new System.Drawing.Size(17, 16);
            this.radioDocx.TabIndex = 7;
            this.radioDocx.TabStop = true;
            this.radioDocx.UseVisualStyleBackColor = true;
            this.radioDocx.Visible = false;
            this.radioDocx.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(12, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(148, 20);
            this.label1.TabIndex = 8;
            this.label1.Text = "Source Code Folder:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(23, 28);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(103, 20);
            this.label2.TabIndex = 9;
            this.label2.Text = "Export Mode:";
            // 
            // cmbExportMode
            // 
            this.cmbExportMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbExportMode.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbExportMode.FormattingEnabled = true;
            this.cmbExportMode.Items.AddRange(new object[] {
            "Smart Ordering",
            "By Feature",
            "By Layer",
            "API First",
            "Flat (Original)"});
            this.cmbExportMode.Location = new System.Drawing.Point(127, 25);
            this.cmbExportMode.Name = "cmbExportMode";
            this.cmbExportMode.Size = new System.Drawing.Size(530, 28);
            this.cmbExportMode.TabIndex = 10;
            this.cmbExportMode.SelectedIndexChanged += new System.EventHandler(this.cmbExportMode_SelectedIndexChanged);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.lblExportModeDesc);
            this.groupBox3.Controls.Add(this.label2);
            this.groupBox3.Controls.Add(this.cmbExportMode);
            this.groupBox3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.groupBox3.Location = new System.Drawing.Point(12, 275);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(676, 160);
            this.groupBox3.TabIndex = 11;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "AI Optimization";
            // 
            // lblExportModeDesc
            // 
            this.lblExportModeDesc.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblExportModeDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblExportModeDesc.Location = new System.Drawing.Point(27, 60);
            this.lblExportModeDesc.Name = "lblExportModeDesc";
            this.lblExportModeDesc.Size = new System.Drawing.Size(630, 90);
            this.lblExportModeDesc.TabIndex = 11;
            this.lblExportModeDesc.Text = "Exports files in dependency order: config → schemas → routes → components. Best f" +
    "or comprehensive AI analysis.";
            // 
            // chkPython
            // 
            this.chkPython.AutoSize = true;
            this.chkPython.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkPython.Location = new System.Drawing.Point(180, 150);
            this.chkPython.Name = "chkPython";
            this.chkPython.Size = new System.Drawing.Size(109, 24);
            this.chkPython.TabIndex = 9;
            this.chkPython.Text = ".py (Python)";
            this.chkPython.UseVisualStyleBackColor = true;
            this.chkPython.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged_4);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(700, 560);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.radioDocx);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.txtFolderPath);
            this.Controls.Add(this.btnBrowseFolder);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AI Code Exporter - Enhanced Edition";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnBrowseFolder;
        private System.Windows.Forms.TextBox txtFolderPath;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox chkJava;
        private System.Windows.Forms.CheckBox chkJs;
        private System.Windows.Forms.CheckBox chkJsx;
        private System.Windows.Forms.CheckBox chkCss;
        private System.Windows.Forms.CheckBox chkHtml;
        private System.Windows.Forms.CheckBox chkJson;
        private System.Windows.Forms.CheckBox chkTs;
        private System.Windows.Forms.CheckBox chkTsx;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.CheckBox chkNodeModules;
        private System.Windows.Forms.RadioButton radioDocx;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbExportMode;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label lblExportModeDesc;
        private System.Windows.Forms.CheckBox chkCsharp;
        private System.Windows.Forms.CheckBox chkPython;
    }
}