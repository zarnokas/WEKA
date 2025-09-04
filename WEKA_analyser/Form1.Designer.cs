namespace WEKA_analyser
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
            this.btnLoadFiles = new System.Windows.Forms.Button();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.btnReadFiles = new System.Windows.Forms.Button();
            this.txtOutput = new System.Windows.Forms.RichTextBox();
            this.btnStats = new System.Windows.Forms.Button();
            this.btnVote = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnLoadFiles
            // 
            this.btnLoadFiles.Location = new System.Drawing.Point(12, 12);
            this.btnLoadFiles.Name = "btnLoadFiles";
            this.btnLoadFiles.Size = new System.Drawing.Size(124, 23);
            this.btnLoadFiles.TabIndex = 0;
            this.btnLoadFiles.Text = "Load file(s)...";
            this.btnLoadFiles.UseVisualStyleBackColor = true;
            this.btnLoadFiles.Click += new System.EventHandler(this.btnLoadFiles_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            this.openFileDialog1.Multiselect = true;
            // 
            // btnReadFiles
            // 
            this.btnReadFiles.Location = new System.Drawing.Point(12, 41);
            this.btnReadFiles.Name = "btnReadFiles";
            this.btnReadFiles.Size = new System.Drawing.Size(124, 23);
            this.btnReadFiles.TabIndex = 1;
            this.btnReadFiles.Text = "Read loaded files";
            this.btnReadFiles.UseVisualStyleBackColor = true;
            this.btnReadFiles.Click += new System.EventHandler(this.btnReadFiles_Click);
            // 
            // txtOutput
            // 
            this.txtOutput.Location = new System.Drawing.Point(142, 12);
            this.txtOutput.Name = "txtOutput";
            this.txtOutput.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.txtOutput.Size = new System.Drawing.Size(649, 589);
            this.txtOutput.TabIndex = 2;
            this.txtOutput.Text = "";
            // 
            // btnStats
            // 
            this.btnStats.Location = new System.Drawing.Point(12, 70);
            this.btnStats.Name = "btnStats";
            this.btnStats.Size = new System.Drawing.Size(124, 23);
            this.btnStats.TabIndex = 3;
            this.btnStats.Text = "Show statistics";
            this.btnStats.UseVisualStyleBackColor = true;
            this.btnStats.Click += new System.EventHandler(this.btnStats_Click);
            // 
            // btnVote
            // 
            this.btnVote.Location = new System.Drawing.Point(12, 99);
            this.btnVote.Name = "btnVote";
            this.btnVote.Size = new System.Drawing.Size(124, 23);
            this.btnVote.TabIndex = 4;
            this.btnVote.Text = "Cast Majority Vote";
            this.btnVote.UseVisualStyleBackColor = true;
            this.btnVote.Click += new System.EventHandler(this.btnVote_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(803, 613);
            this.Controls.Add(this.btnVote);
            this.Controls.Add(this.btnStats);
            this.Controls.Add(this.txtOutput);
            this.Controls.Add(this.btnReadFiles);
            this.Controls.Add(this.btnLoadFiles);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnLoadFiles;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Button btnReadFiles;
        private System.Windows.Forms.RichTextBox txtOutput;
        private System.Windows.Forms.Button btnStats;
        private System.Windows.Forms.Button btnVote;
    }
}

