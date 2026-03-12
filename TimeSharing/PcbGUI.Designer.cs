namespace MultiProgrammedBatchSystem
{
    partial class PcbGUI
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
            this.lstProcessControlBlock = new System.Windows.Forms.ListBox();
            this.btnBackToOS = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lstProcessControlBlock
            // 
            this.lstProcessControlBlock.FormattingEnabled = true;
            this.lstProcessControlBlock.ItemHeight = 16;
            this.lstProcessControlBlock.Location = new System.Drawing.Point(158, 54);
            this.lstProcessControlBlock.Name = "lstProcessControlBlock";
            this.lstProcessControlBlock.Size = new System.Drawing.Size(1004, 260);
            this.lstProcessControlBlock.TabIndex = 0;
            // 
            // btnBackToOS
            // 
            this.btnBackToOS.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBackToOS.Location = new System.Drawing.Point(498, 354);
            this.btnBackToOS.Name = "btnBackToOS";
            this.btnBackToOS.Size = new System.Drawing.Size(357, 50);
            this.btnBackToOS.TabIndex = 10;
            this.btnBackToOS.Text = "BACK TO OS";
            this.btnBackToOS.UseVisualStyleBackColor = true;
            this.btnBackToOS.Click += new System.EventHandler(this.btnBackToOS_Click);
            // 
            // PcbGUI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1374, 450);
            this.Controls.Add(this.btnBackToOS);
            this.Controls.Add(this.lstProcessControlBlock);
            this.Name = "PcbGUI";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PCB";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.PcbGUI_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox lstProcessControlBlock;
        private System.Windows.Forms.Button btnBackToOS;
    }
}