namespace WinFormsApp.Array
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textBox1 = new TextBox();
            label1 = new Label();
            button1 = new Button();
            lblCount = new Label();
            lblsum = new Label();
            lblAverage = new Label();
            lblHigh = new Label();
            lblLow = new Label();
            button2 = new Button();
            textBox2 = new TextBox();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(150, 102);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(293, 383);
            textBox1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(160, 72);
            label1.Name = "label1";
            label1.Size = new Size(140, 25);
            label1.TabIndex = 1;
            label1.Text = "กรอกข้อมูลตัวเลข";
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(464, 102);
            button1.Name = "button1";
            button1.Size = new Size(220, 90);
            button1.TabIndex = 2;
            button1.Text = "Go";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCount.Location = new Point(464, 281);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(104, 25);
            lblCount.TabIndex = 3;
            lblCount.Text = "จำนวนข้อมูล";
            // 
            // lblsum
            // 
            lblsum.AutoSize = true;
            lblsum.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblsum.Location = new Point(464, 332);
            lblsum.Name = "lblsum";
            lblsum.Size = new Size(61, 25);
            lblsum.TabIndex = 4;
            lblsum.Text = "ผลรวม";
            // 
            // lblAverage
            // 
            lblAverage.AutoSize = true;
            lblAverage.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAverage.Location = new Point(464, 382);
            lblAverage.Name = "lblAverage";
            lblAverage.Size = new Size(69, 25);
            lblAverage.TabIndex = 5;
            lblAverage.Text = "ค่าเฉลี่ย";
            // 
            // lblHigh
            // 
            lblHigh.AutoSize = true;
            lblHigh.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHigh.Location = new Point(464, 420);
            lblHigh.Name = "lblHigh";
            lblHigh.Size = new Size(70, 25);
            lblHigh.TabIndex = 6;
            lblHigh.Text = "ค่าสูงสุด";
            // 
            // lblLow
            // 
            lblLow.AutoSize = true;
            lblLow.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLow.Location = new Point(464, 459);
            lblLow.Name = "lblLow";
            lblLow.Size = new Size(73, 25);
            lblLow.TabIndex = 7;
            lblLow.Text = "ค่าต่ำสุด";
            // 
            // button2
            // 
            button2.Location = new Point(786, 102);
            button2.Name = "button2";
            button2.Size = new Size(189, 90);
            button2.TabIndex = 8;
            button2.Text = "Array 2D";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox2.Location = new Point(637, 220);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(465, 369);
            textBox2.TabIndex = 9;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1114, 657);
            Controls.Add(textBox2);
            Controls.Add(button2);
            Controls.Add(lblLow);
            Controls.Add(lblHigh);
            Controls.Add(lblAverage);
            Controls.Add(lblsum);
            Controls.Add(lblCount);
            Controls.Add(button1);
            Controls.Add(label1);
            Controls.Add(textBox1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Label label1;
        private Button button1;
        private Label lblCount;
        private Label lblsum;
        private Label lblAverage;
        private Label lblHigh;
        private Label lblLow;
        private Button button2;
        private TextBox textBox2;
    }
}
