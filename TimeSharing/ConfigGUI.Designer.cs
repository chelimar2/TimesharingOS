namespace MultiProgrammedBatchSystem
{
    partial class ConfigGUI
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
            this.lblQuantum = new System.Windows.Forms.Label();
            this.lblCPUs = new System.Windows.Forms.Label();
            this.lblMaxSize = new System.Windows.Forms.Label();
            this.lblProbability = new System.Windows.Forms.Label();
            this.numQuantum = new System.Windows.Forms.NumericUpDown();
            this.numCPUs = new System.Windows.Forms.NumericUpDown();
            this.numMaxSize = new System.Windows.Forms.NumericUpDown();
            this.numProbability = new System.Windows.Forms.NumericUpDown();
            this.btnSave = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantum)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCPUs)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxSize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numProbability)).BeginInit();
            this.SuspendLayout();
            // 
            // lblQuantum
            // 
            this.lblQuantum.AutoSize = true;
            this.lblQuantum.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuantum.Location = new System.Drawing.Point(77, 83);
            this.lblQuantum.Name = "lblQuantum";
            this.lblQuantum.Size = new System.Drawing.Size(176, 25);
            this.lblQuantum.TabIndex = 0;
            this.lblQuantum.Text = "Quantum Time";
            // 
            // lblCPUs
            // 
            this.lblCPUs.AutoSize = true;
            this.lblCPUs.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCPUs.Location = new System.Drawing.Point(77, 128);
            this.lblCPUs.Name = "lblCPUs";
            this.lblCPUs.Size = new System.Drawing.Size(69, 25);
            this.lblCPUs.TabIndex = 1;
            this.lblCPUs.Text = "CPUs";
            // 
            // lblMaxSize
            // 
            this.lblMaxSize.AutoSize = true;
            this.lblMaxSize.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaxSize.Location = new System.Drawing.Point(77, 171);
            this.lblMaxSize.Name = "lblMaxSize";
            this.lblMaxSize.Size = new System.Drawing.Size(110, 25);
            this.lblMaxSize.TabIndex = 2;
            this.lblMaxSize.Text = "Max Size";
            // 
            // lblProbability
            // 
            this.lblProbability.AutoSize = true;
            this.lblProbability.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProbability.Location = new System.Drawing.Point(77, 215);
            this.lblProbability.Name = "lblProbability";
            this.lblProbability.Size = new System.Drawing.Size(135, 25);
            this.lblProbability.TabIndex = 3;
            this.lblProbability.Text = "Probability";
            // 
            // numQuantum
            // 
            this.numQuantum.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numQuantum.Location = new System.Drawing.Point(321, 85);
            this.numQuantum.Name = "numQuantum";
            this.numQuantum.Size = new System.Drawing.Size(120, 32);
            this.numQuantum.TabIndex = 5;
            // 
            // numCPUs
            // 
            this.numCPUs.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numCPUs.Location = new System.Drawing.Point(321, 128);
            this.numCPUs.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numCPUs.Name = "numCPUs";
            this.numCPUs.Size = new System.Drawing.Size(120, 32);
            this.numCPUs.TabIndex = 6;
            // 
            // numMaxSize
            // 
            this.numMaxSize.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numMaxSize.Location = new System.Drawing.Point(321, 171);
            this.numMaxSize.Name = "numMaxSize";
            this.numMaxSize.Size = new System.Drawing.Size(120, 32);
            this.numMaxSize.TabIndex = 7;
            // 
            // numProbability
            // 
            this.numProbability.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numProbability.Location = new System.Drawing.Point(321, 218);
            this.numProbability.Name = "numProbability";
            this.numProbability.Size = new System.Drawing.Size(120, 32);
            this.numProbability.TabIndex = 8;
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(82, 304);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(115, 53);
            this.btnSave.TabIndex = 9;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click_1);
            // 
            // ConfigGUI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(902, 604);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.numProbability);
            this.Controls.Add(this.numMaxSize);
            this.Controls.Add(this.numCPUs);
            this.Controls.Add(this.numQuantum);
            this.Controls.Add(this.lblProbability);
            this.Controls.Add(this.lblMaxSize);
            this.Controls.Add(this.lblCPUs);
            this.Controls.Add(this.lblQuantum);
            this.Name = "ConfigGUI";
            this.Text = "ConfigGUI";
            this.Load += new System.EventHandler(this.ConfigGUI_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numQuantum)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCPUs)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxSize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numProbability)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblQuantum;
        private System.Windows.Forms.Label lblCPUs;
        private System.Windows.Forms.Label lblMaxSize;
        private System.Windows.Forms.Label lblProbability;
        private System.Windows.Forms.NumericUpDown numQuantum;
        private System.Windows.Forms.NumericUpDown numCPUs;
        private System.Windows.Forms.NumericUpDown numMaxSize;
        private System.Windows.Forms.NumericUpDown numProbability;
        private System.Windows.Forms.Button btnSave;
    }
}