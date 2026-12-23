using TGMTcontrols;

namespace Yololytic
{
    partial class FormExtractVideo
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
            this.pnCamera1 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.rd_frameAndLabel = new System.Windows.Forms.RadioButton();
            this.rd_extractOnly = new System.Windows.Forms.RadioButton();
            this.label6 = new System.Windows.Forms.Label();
            this.txt_resizeImageWidth = new TGMTcontrols.RoundedTextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_skipFrame = new TGMTcontrols.RoundedTextBox();
            this.txt_frameIndex = new TGMTcontrols.RoundedTextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.chk_overWrite = new System.Windows.Forms.CheckBox();
            this.lbl_count = new System.Windows.Forms.Label();
            this.txt_output = new TGMTcontrols.BrowseDir();
            this.btn_start = new TGMTcontrols.DefaultButton();
            this.txt_inputVideo = new TGMTcontrols.BrowseFile();
            this.label3 = new System.Windows.Forms.Label();
            this.listView1 = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.pnCamera1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnCamera1
            // 
            this.pnCamera1.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.pnCamera1.Controls.Add(this.pictureBox1);
            this.pnCamera1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnCamera1.Location = new System.Drawing.Point(0, 124);
            this.pnCamera1.Name = "pnCamera1";
            this.pnCamera1.Size = new System.Drawing.Size(738, 349);
            this.pnCamera1.TabIndex = 21;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.SystemColors.Highlight;
            this.pictureBox1.Location = new System.Drawing.Point(1, 1);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(737, 313);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(250)))));
            this.panel1.Controls.Add(this.rd_frameAndLabel);
            this.panel1.Controls.Add(this.rd_extractOnly);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.txt_resizeImageWidth);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.txt_skipFrame);
            this.panel1.Controls.Add(this.txt_frameIndex);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.chk_overWrite);
            this.panel1.Controls.Add(this.lbl_count);
            this.panel1.Controls.Add(this.txt_output);
            this.panel1.Controls.Add(this.btn_start);
            this.panel1.Controls.Add(this.txt_inputVideo);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1083, 124);
            this.panel1.TabIndex = 38;
            // 
            // rd_frameAndLabel
            // 
            this.rd_frameAndLabel.AutoSize = true;
            this.rd_frameAndLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.rd_frameAndLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.rd_frameAndLabel.Location = new System.Drawing.Point(792, 60);
            this.rd_frameAndLabel.Name = "rd_frameAndLabel";
            this.rd_frameAndLabel.Size = new System.Drawing.Size(112, 21);
            this.rd_frameAndLabel.TabIndex = 36;
            this.rd_frameAndLabel.Text = "Frame + label";
            this.rd_frameAndLabel.UseVisualStyleBackColor = true;
            // 
            // rd_extractOnly
            // 
            this.rd_extractOnly.AutoSize = true;
            this.rd_extractOnly.Checked = true;
            this.rd_extractOnly.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.rd_extractOnly.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.rd_extractOnly.Location = new System.Drawing.Point(687, 60);
            this.rd_extractOnly.Name = "rd_extractOnly";
            this.rd_extractOnly.Size = new System.Drawing.Size(96, 21);
            this.rd_extractOnly.TabIndex = 35;
            this.rd_extractOnly.TabStop = true;
            this.rd_extractOnly.Text = "Frame only";
            this.rd_extractOnly.UseVisualStyleBackColor = true;
            this.rd_extractOnly.CheckedChanged += new System.EventHandler(this.rd_extractOnly_CheckedChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.label6.Location = new System.Drawing.Point(9, 58);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(93, 19);
            this.label6.TabIndex = 34;
            this.label6.Text = "Output folder";
            // 
            // txt_resizeImageWidth
            // 
            this.txt_resizeImageWidth.BackColor = System.Drawing.Color.Transparent;
            this.txt_resizeImageWidth.BackgroundColor = System.Drawing.Color.White;
            this.txt_resizeImageWidth.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(133)))), ((int)(((byte)(200)))));
            // 
            // 
            // 
            this.txt_resizeImageWidth.Button.Active1 = System.Drawing.Color.DodgerBlue;
            this.txt_resizeImageWidth.Button.Active2 = System.Drawing.Color.DeepSkyBlue;
            this.txt_resizeImageWidth.Button.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.txt_resizeImageWidth.Button.Icon = null;
            this.txt_resizeImageWidth.Button.ImageLocation = new System.Drawing.Point(0, 0);
            this.txt_resizeImageWidth.Button.ImageSize = new System.Drawing.Size(22, 22);
            this.txt_resizeImageWidth.Button.Inactive1 = System.Drawing.Color.DeepSkyBlue;
            this.txt_resizeImageWidth.Button.Inactive2 = System.Drawing.Color.DodgerBlue;
            this.txt_resizeImageWidth.Button.Location = new System.Drawing.Point(0, 0);
            this.txt_resizeImageWidth.Button.Name = "";
            this.txt_resizeImageWidth.Button.Radius = 0;
            this.txt_resizeImageWidth.Button.Stroke = 0;
            this.txt_resizeImageWidth.Button.StrokeColor = System.Drawing.Color.Gray;
            this.txt_resizeImageWidth.Button.TabIndex = 1;
            this.txt_resizeImageWidth.Button.Transparency = false;
            this.txt_resizeImageWidth.Button.Visible = false;
            this.txt_resizeImageWidth.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txt_resizeImageWidth.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txt_resizeImageWidth.Location = new System.Drawing.Point(577, 88);
            this.txt_resizeImageWidth.Multiline = false;
            this.txt_resizeImageWidth.Name = "txt_resizeImageWidth";
            this.txt_resizeImageWidth.NumberOnly = true;
            this.txt_resizeImageWidth.Padding = new System.Windows.Forms.Padding(5);
            this.txt_resizeImageWidth.Radius = 4;
            this.txt_resizeImageWidth.Size = new System.Drawing.Size(65, 30);
            this.txt_resizeImageWidth.TabIndex = 33;
            this.txt_resizeImageWidth.TabStop = false;
            this.txt_resizeImageWidth.Text = "0";
            this.txt_resizeImageWidth.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txt_resizeImageWidth.TextChanged += new System.EventHandler(this.txt_maxImageWidth_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.label2.Location = new System.Drawing.Point(451, 94);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(125, 19);
            this.label2.TabIndex = 32;
            this.label2.Text = "Resize image width";
            // 
            // txt_skipFrame
            // 
            this.txt_skipFrame.BackColor = System.Drawing.Color.Transparent;
            this.txt_skipFrame.BackgroundColor = System.Drawing.Color.White;
            this.txt_skipFrame.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(133)))), ((int)(((byte)(200)))));
            // 
            // 
            // 
            this.txt_skipFrame.Button.Active1 = System.Drawing.Color.DodgerBlue;
            this.txt_skipFrame.Button.Active2 = System.Drawing.Color.DeepSkyBlue;
            this.txt_skipFrame.Button.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.txt_skipFrame.Button.Icon = null;
            this.txt_skipFrame.Button.ImageLocation = new System.Drawing.Point(0, 0);
            this.txt_skipFrame.Button.ImageSize = new System.Drawing.Size(22, 22);
            this.txt_skipFrame.Button.Inactive1 = System.Drawing.Color.DeepSkyBlue;
            this.txt_skipFrame.Button.Inactive2 = System.Drawing.Color.DodgerBlue;
            this.txt_skipFrame.Button.Location = new System.Drawing.Point(0, 0);
            this.txt_skipFrame.Button.Name = "";
            this.txt_skipFrame.Button.Radius = 0;
            this.txt_skipFrame.Button.Stroke = 0;
            this.txt_skipFrame.Button.StrokeColor = System.Drawing.Color.Gray;
            this.txt_skipFrame.Button.TabIndex = 1;
            this.txt_skipFrame.Button.Transparency = false;
            this.txt_skipFrame.Button.Visible = false;
            this.txt_skipFrame.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txt_skipFrame.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txt_skipFrame.Location = new System.Drawing.Point(374, 88);
            this.txt_skipFrame.Multiline = false;
            this.txt_skipFrame.Name = "txt_skipFrame";
            this.txt_skipFrame.NumberOnly = true;
            this.txt_skipFrame.Padding = new System.Windows.Forms.Padding(5);
            this.txt_skipFrame.Radius = 4;
            this.txt_skipFrame.Size = new System.Drawing.Size(65, 30);
            this.txt_skipFrame.TabIndex = 30;
            this.txt_skipFrame.TabStop = false;
            this.txt_skipFrame.Text = "1";
            this.txt_skipFrame.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txt_skipFrame.TextChanged += new System.EventHandler(this.txt_frameStep_TextChanged);
            // 
            // txt_frameIndex
            // 
            this.txt_frameIndex.BackColor = System.Drawing.Color.Transparent;
            this.txt_frameIndex.BackgroundColor = System.Drawing.Color.White;
            this.txt_frameIndex.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(133)))), ((int)(((byte)(200)))));
            // 
            // 
            // 
            this.txt_frameIndex.Button.Active1 = System.Drawing.Color.DodgerBlue;
            this.txt_frameIndex.Button.Active2 = System.Drawing.Color.DeepSkyBlue;
            this.txt_frameIndex.Button.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.txt_frameIndex.Button.Icon = null;
            this.txt_frameIndex.Button.ImageLocation = new System.Drawing.Point(0, 0);
            this.txt_frameIndex.Button.ImageSize = new System.Drawing.Size(22, 22);
            this.txt_frameIndex.Button.Inactive1 = System.Drawing.Color.DeepSkyBlue;
            this.txt_frameIndex.Button.Inactive2 = System.Drawing.Color.DodgerBlue;
            this.txt_frameIndex.Button.Location = new System.Drawing.Point(0, 0);
            this.txt_frameIndex.Button.Name = "";
            this.txt_frameIndex.Button.Radius = 0;
            this.txt_frameIndex.Button.Stroke = 0;
            this.txt_frameIndex.Button.StrokeColor = System.Drawing.Color.Gray;
            this.txt_frameIndex.Button.TabIndex = 1;
            this.txt_frameIndex.Button.Transparency = false;
            this.txt_frameIndex.Button.Visible = false;
            this.txt_frameIndex.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txt_frameIndex.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txt_frameIndex.Location = new System.Drawing.Point(202, 88);
            this.txt_frameIndex.Multiline = false;
            this.txt_frameIndex.Name = "txt_frameIndex";
            this.txt_frameIndex.NumberOnly = true;
            this.txt_frameIndex.Padding = new System.Windows.Forms.Padding(5);
            this.txt_frameIndex.Radius = 4;
            this.txt_frameIndex.Size = new System.Drawing.Size(80, 30);
            this.txt_frameIndex.TabIndex = 29;
            this.txt_frameIndex.TabStop = false;
            this.txt_frameIndex.Text = "1";
            this.txt_frameIndex.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txt_frameIndex.TextChanged += new System.EventHandler(this.txt_frameIndex_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.label5.Location = new System.Drawing.Point(115, 92);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(77, 19);
            this.label5.TabIndex = 27;
            this.label5.Text = "Start frame";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.label1.Location = new System.Drawing.Point(294, 92);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(77, 19);
            this.label1.TabIndex = 25;
            this.label1.Text = "Frame step";
            // 
            // chk_overWrite
            // 
            this.chk_overWrite.AutoSize = true;
            this.chk_overWrite.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chk_overWrite.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.chk_overWrite.Location = new System.Drawing.Point(12, 90);
            this.chk_overWrite.Name = "chk_overWrite";
            this.chk_overWrite.Size = new System.Drawing.Size(88, 23);
            this.chk_overWrite.TabIndex = 24;
            this.chk_overWrite.Text = "Overwrite";
            this.chk_overWrite.UseVisualStyleBackColor = true;
            this.chk_overWrite.CheckedChanged += new System.EventHandler(this.chk_overWrite_CheckedChanged);
            // 
            // lbl_count
            // 
            this.lbl_count.AutoSize = true;
            this.lbl_count.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lbl_count.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.lbl_count.Location = new System.Drawing.Point(734, 94);
            this.lbl_count.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_count.Name = "lbl_count";
            this.lbl_count.Size = new System.Drawing.Size(47, 19);
            this.lbl_count.TabIndex = 18;
            this.lbl_count.Text = "Count";
            // 
            // txt_output
            // 
            this.txt_output.BackColor = System.Drawing.Color.Transparent;
            this.txt_output.BackgroundColor = System.Drawing.Color.White;
            this.txt_output.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(133)))), ((int)(((byte)(200)))));
            this.txt_output.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_output.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txt_output.Location = new System.Drawing.Point(116, 51);
            this.txt_output.Name = "txt_output";
            this.txt_output.Padding = new System.Windows.Forms.Padding(5);
            this.txt_output.Size = new System.Drawing.Size(563, 30);
            this.txt_output.TabIndex = 12;
            this.txt_output.TextChanged += new System.EventHandler(this.txt_output_TextChanged);
            // 
            // btn_start
            // 
            this.btn_start.Active1 = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(168)))), ((int)(((byte)(183)))));
            this.btn_start.Active2 = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(164)))), ((int)(((byte)(183)))));
            this.btn_start.BackColor = System.Drawing.Color.Transparent;
            this.btn_start.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btn_start.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btn_start.ForeColor = System.Drawing.Color.White;
            this.btn_start.Icon = null;
            this.btn_start.ImageLocation = new System.Drawing.Point(0, 0);
            this.btn_start.ImageSize = new System.Drawing.Size(0, 0);
            this.btn_start.Inactive1 = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(188)))), ((int)(((byte)(210)))));
            this.btn_start.Inactive2 = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(167)))), ((int)(((byte)(188)))));
            this.btn_start.Location = new System.Drawing.Point(685, 13);
            this.btn_start.Name = "btn_start";
            this.btn_start.Radius = 6;
            this.btn_start.Size = new System.Drawing.Size(98, 33);
            this.btn_start.Stroke = 0;
            this.btn_start.StrokeColor = System.Drawing.Color.Gray;
            this.btn_start.TabIndex = 10;
            this.btn_start.Text = "Start";
            this.btn_start.Transparency = false;
            this.btn_start.Click += new System.EventHandler(this.btn_start_Click);
            // 
            // txt_inputVideo
            // 
            this.txt_inputVideo.BackColor = System.Drawing.Color.Transparent;
            this.txt_inputVideo.BackgroundColor = System.Drawing.Color.White;
            this.txt_inputVideo.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(133)))), ((int)(((byte)(200)))));
            this.txt_inputVideo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_inputVideo.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txt_inputVideo.Location = new System.Drawing.Point(116, 14);
            this.txt_inputVideo.Name = "txt_inputVideo";
            this.txt_inputVideo.Padding = new System.Windows.Forms.Padding(5);
            this.txt_inputVideo.Pattern = "";
            this.txt_inputVideo.Size = new System.Drawing.Size(563, 30);
            this.txt_inputVideo.TabIndex = 9;
            this.txt_inputVideo.TextChanged += new System.EventHandler(this.txt_inputVideo_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.label3.Location = new System.Drawing.Point(9, 21);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(79, 19);
            this.label3.TabIndex = 8;
            this.label3.Text = "Input video";
            // 
            // listView1
            // 
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3});
            this.listView1.Dock = System.Windows.Forms.DockStyle.Right;
            this.listView1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.listView1.FullRowSelect = true;
            this.listView1.GridLines = true;
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(738, 124);
            this.listView1.MultiSelect = false;
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(345, 349);
            this.listView1.TabIndex = 39;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Idx";
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Image path";
            this.columnHeader2.Width = 200;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Count";
            // 
            // FormExtractVideo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1083, 473);
            this.Controls.Add(this.pnCamera1);
            this.Controls.Add(this.listView1);
            this.Controls.Add(this.panel1);
            this.Name = "FormExtractVideo";
            this.Text = "FormExtract";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormExtract_FormClosing);
            this.Load += new System.EventHandler(this.FormExtract_Load);
            this.SizeChanged += new System.EventHandler(this.FormExtract_SizeChanged);
            this.pnCamera1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnCamera1;
        private System.Windows.Forms.Panel panel1;
        private DefaultButton btn_start;
        private BrowseFile txt_inputVideo;
        private System.Windows.Forms.Label label3;
        private BrowseDir txt_output;
        private System.Windows.Forms.Label lbl_count;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.CheckBox chk_overWrite;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
        private RoundedTextBox txt_frameIndex;
        private RoundedTextBox txt_skipFrame;
        private RoundedTextBox txt_resizeImageWidth;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.RadioButton rd_frameAndLabel;
        private System.Windows.Forms.RadioButton rd_extractOnly;
    }
}