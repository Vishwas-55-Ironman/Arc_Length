namespace Arc_Length
{
    partial class ArcLengthForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textBoxDiameter = new System.Windows.Forms.TextBox();
            this.textBoxAngle = new System.Windows.Forms.TextBox();
            this.LableResult = new System.Windows.Forms.Label();
            this.LableResultFraction = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(146, 98);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Enter Diameter";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(146, 145);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(76, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Enter Angle";
            // 
            // textBoxDiameter
            // 
            this.textBoxDiameter.Location = new System.Drawing.Point(277, 98);
            this.textBoxDiameter.Name = "textBoxDiameter";
            this.textBoxDiameter.Size = new System.Drawing.Size(100, 22);
            this.textBoxDiameter.TabIndex = 2;
            // 
            // textBoxAngle
            // 
            this.textBoxAngle.Location = new System.Drawing.Point(277, 145);
            this.textBoxAngle.Name = "textBoxAngle";
            this.textBoxAngle.Size = new System.Drawing.Size(100, 22);
            this.textBoxAngle.TabIndex = 3;
            // 
            // LableResult
            // 
            this.LableResult.AutoSize = true;
            this.LableResult.Location = new System.Drawing.Point(302, 273);
            this.LableResult.Name = "LableResult";
            this.LableResult.Size = new System.Drawing.Size(64, 16);
            this.LableResult.TabIndex = 5;
            this.LableResult.Text = "Message";
            // 
            // LableResultFraction
            // 
            this.LableResultFraction.AutoSize = true;
            this.LableResultFraction.Location = new System.Drawing.Point(302, 325);
            this.LableResultFraction.Name = "LableResultFraction";
            this.LableResultFraction.Size = new System.Drawing.Size(64, 16);
            this.LableResultFraction.TabIndex = 6;
            this.LableResultFraction.Text = "Message";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(291, 210);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 7;
            this.button1.Text = "Calculate";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // ArcLengthForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.LableResultFraction);
            this.Controls.Add(this.LableResult);
            this.Controls.Add(this.textBoxAngle);
            this.Controls.Add(this.textBoxDiameter);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "ArcLengthForm";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBoxDiameter;
        private System.Windows.Forms.TextBox textBoxAngle;
        private System.Windows.Forms.Label LableResult;
        private System.Windows.Forms.Label LableResultFraction;
        private System.Windows.Forms.Button button1;
    }
}