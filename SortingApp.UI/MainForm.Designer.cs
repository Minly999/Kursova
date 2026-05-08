namespace SortingApp.UI
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.groupBoxGen = new System.Windows.Forms.GroupBox();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.cmbGenMode = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.numMaxVal = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.numMinVal = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.numSize = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBoxSort = new System.Windows.Forms.GroupBox();
            this.btnSort = new System.Windows.Forms.Button();
            this.cmbSortOrder = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cmbAlgorithm = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBoxFile = new System.Windows.Forms.GroupBox();
            this.btnLoad = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.groupBoxMetrics = new System.Windows.Forms.GroupBox();
            this.lblSwaps = new System.Windows.Forms.Label();
            this.lblComparisons = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.picVisualizer = new System.Windows.Forms.PictureBox();
            this.txtArrayOutput = new System.Windows.Forms.TextBox();
            this.groupBoxGen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxVal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMinVal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSize)).BeginInit();
            this.groupBoxSort.SuspendLayout();
            this.groupBoxFile.SuspendLayout();
            this.groupBoxMetrics.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picVisualizer)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBoxGen
            // 
            this.groupBoxGen.Controls.Add(this.btnGenerate);
            this.groupBoxGen.Controls.Add(this.cmbGenMode);
            this.groupBoxGen.Controls.Add(this.label4);
            this.groupBoxGen.Controls.Add(this.numMaxVal);
            this.groupBoxGen.Controls.Add(this.label3);
            this.groupBoxGen.Controls.Add(this.numMinVal);
            this.groupBoxGen.Controls.Add(this.label2);
            this.groupBoxGen.Controls.Add(this.numSize);
            this.groupBoxGen.Controls.Add(this.label1);
            this.groupBoxGen.Location = new System.Drawing.Point(12, 12);
            this.groupBoxGen.Name = "groupBoxGen";
            this.groupBoxGen.Size = new System.Drawing.Size(250, 190);
            this.groupBoxGen.TabIndex = 0;
            this.groupBoxGen.TabStop = false;
            this.groupBoxGen.Text = "Array Generation";
            // 
            // btnGenerate
            // 
            this.btnGenerate.Location = new System.Drawing.Point(9, 148);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(225, 30);
            this.btnGenerate.TabIndex = 8;
            this.btnGenerate.Text = "Generate Array";
            this.btnGenerate.UseVisualStyleBackColor = true;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            // 
            // cmbGenMode
            // 
            this.cmbGenMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGenMode.FormattingEnabled = true;
            this.cmbGenMode.Location = new System.Drawing.Point(89, 114);
            this.cmbGenMode.Name = "cmbGenMode";
            this.cmbGenMode.Size = new System.Drawing.Size(145, 23);
            this.cmbGenMode.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 117);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 15);
            this.label4.TabIndex = 6;
            this.label4.Text = "Mode:";
            // 
            // numMaxVal
            // 
            this.numMaxVal.Location = new System.Drawing.Point(89, 85);
            this.numMaxVal.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numMaxVal.Minimum = new decimal(new int[] { 100000, 0, 0, -2147483648 });
            this.numMaxVal.Name = "numMaxVal";
            this.numMaxVal.Size = new System.Drawing.Size(145, 23);
            this.numMaxVal.TabIndex = 5;
            this.numMaxVal.Value = new decimal(new int[] { 10000, 0, 0, 0 });
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 87);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(64, 15);
            this.label3.TabIndex = 4;
            this.label3.Text = "Max Value:";
            // 
            // numMinVal
            // 
            this.numMinVal.Location = new System.Drawing.Point(89, 56);
            this.numMinVal.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numMinVal.Minimum = new decimal(new int[] { 100000, 0, 0, -2147483648 });
            this.numMinVal.Name = "numMinVal";
            this.numMinVal.Size = new System.Drawing.Size(145, 23);
            this.numMinVal.TabIndex = 3;
            this.numMinVal.Value = new decimal(new int[] { 10000, 0, 0, -2147483648 });
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 58);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(62, 15);
            this.label2.TabIndex = 2;
            this.label2.Text = "Min Value:";
            // 
            // numSize
            // 
            this.numSize.Location = new System.Drawing.Point(89, 27);
            this.numSize.Maximum = new decimal(new int[] { 50000, 0, 0, 0 });
            this.numSize.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
            this.numSize.Name = "numSize";
            this.numSize.Size = new System.Drawing.Size(145, 23);
            this.numSize.TabIndex = 1;
            this.numSize.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(61, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Size (N):";
            // 
            // groupBoxSort
            // 
            this.groupBoxSort.Controls.Add(this.btnSort);
            this.groupBoxSort.Controls.Add(this.cmbSortOrder);
            this.groupBoxSort.Controls.Add(this.label6);
            this.groupBoxSort.Controls.Add(this.cmbAlgorithm);
            this.groupBoxSort.Controls.Add(this.label5);
            this.groupBoxSort.Location = new System.Drawing.Point(12, 215);
            this.groupBoxSort.Name = "groupBoxSort";
            this.groupBoxSort.Size = new System.Drawing.Size(250, 130);
            this.groupBoxSort.TabIndex = 1;
            this.groupBoxSort.TabStop = false;
            this.groupBoxSort.Text = "Sorting Settings";
            // 
            // btnSort
            // 
            this.btnSort.Location = new System.Drawing.Point(9, 90);
            this.btnSort.Name = "btnSort";
            this.btnSort.Size = new System.Drawing.Size(225, 30);
            this.btnSort.TabIndex = 11;
            this.btnSort.Text = "Sort Array";
            this.btnSort.UseVisualStyleBackColor = true;
            this.btnSort.Click += new System.EventHandler(this.btnSort_Click);
            // 
            // cmbSortOrder
            // 
            this.cmbSortOrder.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSortOrder.FormattingEnabled = true;
            this.cmbSortOrder.Location = new System.Drawing.Point(89, 57);
            this.cmbSortOrder.Name = "cmbSortOrder";
            this.cmbSortOrder.Size = new System.Drawing.Size(145, 23);
            this.cmbSortOrder.TabIndex = 10;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 60);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(40, 15);
            this.label6.TabIndex = 9;
            this.label6.Text = "Order:";
            // 
            // cmbAlgorithm
            // 
            this.cmbAlgorithm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAlgorithm.FormattingEnabled = true;
            this.cmbAlgorithm.Location = new System.Drawing.Point(89, 28);
            this.cmbAlgorithm.Name = "cmbAlgorithm";
            this.cmbAlgorithm.Size = new System.Drawing.Size(145, 23);
            this.cmbAlgorithm.TabIndex = 8;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 31);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(64, 15);
            this.label5.TabIndex = 1;
            this.label5.Text = "Algorithm:";
            // 
            // groupBoxFile
            // 
            this.groupBoxFile.Controls.Add(this.btnLoad);
            this.groupBoxFile.Controls.Add(this.btnSave);
            this.groupBoxFile.Location = new System.Drawing.Point(12, 355);
            this.groupBoxFile.Name = "groupBoxFile";
            this.groupBoxFile.Size = new System.Drawing.Size(250, 65);
            this.groupBoxFile.TabIndex = 2;
            this.groupBoxFile.TabStop = false;
            this.groupBoxFile.Text = "File Operations";
            // 
            // btnLoad
            // 
            this.btnLoad.Location = new System.Drawing.Point(130, 25);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(110, 25);
            this.btnLoad.TabIndex = 1;
            this.btnLoad.Text = "Load from File";
            this.btnLoad.UseVisualStyleBackColor = true;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(9, 25);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(110, 25);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "Save to File";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // groupBoxMetrics
            // 
            this.groupBoxMetrics.Controls.Add(this.lblSwaps);
            this.groupBoxMetrics.Controls.Add(this.lblComparisons);
            this.groupBoxMetrics.Controls.Add(this.lblTime);
            this.groupBoxMetrics.Location = new System.Drawing.Point(12, 435);
            this.groupBoxMetrics.Name = "groupBoxMetrics";
            this.groupBoxMetrics.Size = new System.Drawing.Size(250, 105);
            this.groupBoxMetrics.TabIndex = 3;
            this.groupBoxMetrics.TabStop = false;
            this.groupBoxMetrics.Text = "Metrics";
            // 
            // lblSwaps
            // 
            this.lblSwaps.AutoSize = true;
            this.lblSwaps.Location = new System.Drawing.Point(9, 75);
            this.lblSwaps.Name = "lblSwaps";
            this.lblSwaps.Size = new System.Drawing.Size(51, 15);
            this.lblSwaps.TabIndex = 2;
            this.lblSwaps.Text = "Swaps: 0";
            // 
            // lblComparisons
            // 
            this.lblComparisons.AutoSize = true;
            this.lblComparisons.Location = new System.Drawing.Point(9, 50);
            this.lblComparisons.Name = "lblComparisons";
            this.lblComparisons.Size = new System.Drawing.Size(89, 15);
            this.lblComparisons.TabIndex = 1;
            this.lblComparisons.Text = "Comparisons: 0";
            // 
            // lblTime
            // 
            this.lblTime.AutoSize = true;
            this.lblTime.Location = new System.Drawing.Point(9, 25);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(120, 15);
            this.lblTime.TabIndex = 0;
            this.lblTime.Text = "Execution Time: 0 ms";
            // 
            // picVisualizer
            // 
            this.picVisualizer.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.picVisualizer.BackColor = System.Drawing.Color.White;
            this.picVisualizer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picVisualizer.Location = new System.Drawing.Point(275, 18);
            this.picVisualizer.Name = "picVisualizer";
            this.picVisualizer.Size = new System.Drawing.Size(680, 400);
            this.picVisualizer.TabIndex = 4;
            this.picVisualizer.TabStop = false;
            // 
            // txtArrayOutput
            // 
            this.txtArrayOutput.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtArrayOutput.Location = new System.Drawing.Point(275, 435);
            this.txtArrayOutput.Multiline = true;
            this.txtArrayOutput.Name = "txtArrayOutput";
            this.txtArrayOutput.ReadOnly = true;
            this.txtArrayOutput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtArrayOutput.Size = new System.Drawing.Size(680, 105);
            this.txtArrayOutput.TabIndex = 5;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(967, 556);
            this.Controls.Add(this.txtArrayOutput);
            this.Controls.Add(this.picVisualizer);
            this.Controls.Add(this.groupBoxMetrics);
            this.Controls.Add(this.groupBoxFile);
            this.Controls.Add(this.groupBoxSort);
            this.Controls.Add(this.groupBoxGen);
            this.MinimumSize = new System.Drawing.Size(800, 500);
            this.Name = "MainForm";
            this.Text = "Sorting Algorithms Analysis";
            this.groupBoxGen.ResumeLayout(false);
            this.groupBoxGen.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxVal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMinVal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSize)).EndInit();
            this.groupBoxSort.ResumeLayout(false);
            this.groupBoxSort.PerformLayout();
            this.groupBoxFile.ResumeLayout(false);
            this.groupBoxMetrics.ResumeLayout(false);
            this.groupBoxMetrics.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picVisualizer)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.GroupBox groupBoxGen;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown numSize;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown numMinVal;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbGenMode;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown numMaxVal;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.GroupBox groupBoxSort;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbAlgorithm;
        private System.Windows.Forms.ComboBox cmbSortOrder;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnSort;
        private System.Windows.Forms.GroupBox groupBoxFile;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.GroupBox groupBoxMetrics;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Label lblComparisons;
        private System.Windows.Forms.Label lblSwaps;
        private System.Windows.Forms.PictureBox picVisualizer;
        private System.Windows.Forms.TextBox txtArrayOutput;
    }
}