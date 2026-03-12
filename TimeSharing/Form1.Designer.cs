namespace MultiProgrammedBatchSystem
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
            this.lstNew = new System.Windows.Forms.ListBox();
            this.lstReady = new System.Windows.Forms.ListBox();
            this.lstFinished = new System.Windows.Forms.ListBox();
            this.btnClockTick = new System.Windows.Forms.Button();
            this.lblNew = new System.Windows.Forms.Label();
            this.lblReady = new System.Windows.Forms.Label();
            this.lblFinished = new System.Windows.Forms.Label();
            this.pnlCPU = new System.Windows.Forms.Panel();
            this.lstCPUStatus = new System.Windows.Forms.ListBox();
            this.lblRUNNING = new System.Windows.Forms.Label();
            this.btnProcessControlBlock = new System.Windows.Forms.Button();
            this.lstBlocked = new System.Windows.Forms.ListBox();
            this.pnlCPU.SuspendLayout();
            this.SuspendLayout();
            // 
            // lstNew
            // 
            this.lstNew.Font = new System.Drawing.Font("Verdana", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstNew.FormattingEnabled = true;
            this.lstNew.HorizontalScrollbar = true;
            this.lstNew.ItemHeight = 22;
            this.lstNew.Location = new System.Drawing.Point(56, 106);
            this.lstNew.Name = "lstNew";
            this.lstNew.Size = new System.Drawing.Size(363, 246);
            this.lstNew.TabIndex = 0;
            // 
            // lstReady
            // 
            this.lstReady.Font = new System.Drawing.Font("Verdana", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstReady.FormattingEnabled = true;
            this.lstReady.HorizontalScrollbar = true;
            this.lstReady.ItemHeight = 22;
            this.lstReady.Location = new System.Drawing.Point(447, 106);
            this.lstReady.Name = "lstReady";
            this.lstReady.Size = new System.Drawing.Size(354, 246);
            this.lstReady.TabIndex = 1;
            // 
            // lstFinished
            // 
            this.lstFinished.Font = new System.Drawing.Font("Verdana", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstFinished.FormattingEnabled = true;
            this.lstFinished.HorizontalScrollbar = true;
            this.lstFinished.ItemHeight = 22;
            this.lstFinished.Location = new System.Drawing.Point(1373, 106);
            this.lstFinished.Name = "lstFinished";
            this.lstFinished.Size = new System.Drawing.Size(293, 246);
            this.lstFinished.TabIndex = 2;
            // 
            // btnClockTick
            // 
            this.btnClockTick.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClockTick.Location = new System.Drawing.Point(624, 395);
            this.btnClockTick.Name = "btnClockTick";
            this.btnClockTick.Size = new System.Drawing.Size(233, 50);
            this.btnClockTick.TabIndex = 3;
            this.btnClockTick.Text = "Clock Tick";
            this.btnClockTick.UseVisualStyleBackColor = true;
            this.btnClockTick.Click += new System.EventHandler(this.btnClockTick_Click);
            // 
            // lblNew
            // 
            this.lblNew.AutoSize = true;
            this.lblNew.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNew.ForeColor = System.Drawing.Color.Red;
            this.lblNew.Location = new System.Drawing.Point(51, 58);
            this.lblNew.Name = "lblNew";
            this.lblNew.Size = new System.Drawing.Size(66, 25);
            this.lblNew.TabIndex = 4;
            this.lblNew.Text = "NEW";
            this.lblNew.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblReady
            // 
            this.lblReady.AutoSize = true;
            this.lblReady.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReady.ForeColor = System.Drawing.Color.Red;
            this.lblReady.Location = new System.Drawing.Point(442, 58);
            this.lblReady.Name = "lblReady";
            this.lblReady.Size = new System.Drawing.Size(90, 25);
            this.lblReady.TabIndex = 5;
            this.lblReady.Text = "READY";
            // 
            // lblFinished
            // 
            this.lblFinished.AutoSize = true;
            this.lblFinished.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFinished.ForeColor = System.Drawing.Color.Red;
            this.lblFinished.Location = new System.Drawing.Point(1368, 58);
            this.lblFinished.Name = "lblFinished";
            this.lblFinished.Size = new System.Drawing.Size(126, 25);
            this.lblFinished.TabIndex = 6;
            this.lblFinished.Text = "FINISHED";
            // 
            // pnlCPU
            // 
            this.pnlCPU.Controls.Add(this.lstCPUStatus);
            this.pnlCPU.Location = new System.Drawing.Point(865, 106);
            this.pnlCPU.Name = "pnlCPU";
            this.pnlCPU.Size = new System.Drawing.Size(451, 194);
            this.pnlCPU.TabIndex = 7;
            // 
            // lstCPUStatus
            // 
            this.lstCPUStatus.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstCPUStatus.FormattingEnabled = true;
            this.lstCPUStatus.ItemHeight = 25;
            this.lstCPUStatus.Location = new System.Drawing.Point(13, 21);
            this.lstCPUStatus.Name = "lstCPUStatus";
            this.lstCPUStatus.Size = new System.Drawing.Size(413, 154);
            this.lstCPUStatus.TabIndex = 10;
            this.lstCPUStatus.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // lblRUNNING
            // 
            this.lblRUNNING.AutoSize = true;
            this.lblRUNNING.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRUNNING.ForeColor = System.Drawing.Color.Red;
            this.lblRUNNING.Location = new System.Drawing.Point(1027, 58);
            this.lblRUNNING.Name = "lblRUNNING";
            this.lblRUNNING.Size = new System.Drawing.Size(122, 25);
            this.lblRUNNING.TabIndex = 8;
            this.lblRUNNING.Text = "RUNNING";
            // 
            // btnProcessControlBlock
            // 
            this.btnProcessControlBlock.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProcessControlBlock.Location = new System.Drawing.Point(1309, 395);
            this.btnProcessControlBlock.Name = "btnProcessControlBlock";
            this.btnProcessControlBlock.Size = new System.Drawing.Size(357, 50);
            this.btnProcessControlBlock.TabIndex = 9;
            this.btnProcessControlBlock.Text = "PROCESS CONTROL BLOCK";
            this.btnProcessControlBlock.UseVisualStyleBackColor = true;
            this.btnProcessControlBlock.Click += new System.EventHandler(this.btnProcessControlBlock_Click);
            // 
            // lstBlocked
            // 
            this.lstBlocked.Font = new System.Drawing.Font("Verdana", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstBlocked.FormattingEnabled = true;
            this.lstBlocked.HorizontalScrollbar = true;
            this.lstBlocked.ItemHeight = 22;
            this.lstBlocked.Location = new System.Drawing.Point(904, 322);
            this.lstBlocked.Name = "lstBlocked";
            this.lstBlocked.Size = new System.Drawing.Size(354, 246);
            this.lstBlocked.TabIndex = 10;
            this.lstBlocked.SelectedIndexChanged += new System.EventHandler(this.lstBlock_SelectedIndexChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1736, 637);
            this.Controls.Add(this.lstBlocked);
            this.Controls.Add(this.btnProcessControlBlock);
            this.Controls.Add(this.lblRUNNING);
            this.Controls.Add(this.pnlCPU);
            this.Controls.Add(this.lblFinished);
            this.Controls.Add(this.lblReady);
            this.Controls.Add(this.lblNew);
            this.Controls.Add(this.btnClockTick);
            this.Controls.Add(this.lstFinished);
            this.Controls.Add(this.lstReady);
            this.Controls.Add(this.lstNew);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "TimeSharing";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnlCPU.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox lstNew;
        private System.Windows.Forms.ListBox lstReady;
        private System.Windows.Forms.ListBox lstFinished;
        private System.Windows.Forms.Button btnClockTick;
        private System.Windows.Forms.Label lblNew;
        private System.Windows.Forms.Label lblReady;
        private System.Windows.Forms.Label lblFinished;
        private System.Windows.Forms.Panel pnlCPU;
        private System.Windows.Forms.Label lblRUNNING;
        private System.Windows.Forms.Button btnProcessControlBlock;
        private System.Windows.Forms.ListBox lstCPUStatus;
        private System.Windows.Forms.ListBox lstBlocked;
    }
}

