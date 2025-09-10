namespace Calculator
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
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            button9 = new Button();
            button10 = new Button();
            button11 = new Button();
            textBox1 = new TextBox();
            button12 = new Button();
            button13 = new Button();
            button14 = new Button();
            button15 = new Button();
            button16 = new Button();
            button17 = new Button();
            button18 = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(30, 256);
            button1.Name = "button1";
            button1.Size = new Size(34, 23);
            button1.TabIndex = 0;
            button1.Text = "1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button_Click;
            // 
            // button2
            // 
            button2.Location = new Point(70, 256);
            button2.Name = "button2";
            button2.Size = new Size(34, 23);
            button2.TabIndex = 1;
            button2.Text = "2";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button_Click;
            // 
            // button3
            // 
            button3.Location = new Point(110, 256);
            button3.Name = "button3";
            button3.Size = new Size(34, 23);
            button3.TabIndex = 2;
            button3.Text = "3";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button_Click;
            // 
            // button4
            // 
            button4.Location = new Point(30, 216);
            button4.Name = "button4";
            button4.Size = new Size(34, 23);
            button4.TabIndex = 3;
            button4.Text = "4";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button_Click;
            // 
            // button5
            // 
            button5.Location = new Point(70, 216);
            button5.Name = "button5";
            button5.Size = new Size(34, 23);
            button5.TabIndex = 4;
            button5.Text = "5";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button_Click;
            // 
            // button6
            // 
            button6.Location = new Point(110, 216);
            button6.Name = "button6";
            button6.Size = new Size(34, 23);
            button6.TabIndex = 5;
            button6.Text = "6";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button_Click;
            // 
            // button7
            // 
            button7.Location = new Point(110, 295);
            button7.Name = "button7";
            button7.Size = new Size(34, 23);
            button7.TabIndex = 6;
            button7.Text = ".";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button_Click;
            // 
            // button8
            // 
            button8.Location = new Point(30, 178);
            button8.Name = "button8";
            button8.Size = new Size(34, 23);
            button8.TabIndex = 7;
            button8.Text = "7";
            button8.UseVisualStyleBackColor = true;
            button8.Click += button_Click;
            // 
            // button9
            // 
            button9.Location = new Point(70, 178);
            button9.Name = "button9";
            button9.Size = new Size(34, 23);
            button9.TabIndex = 8;
            button9.Text = "8";
            button9.UseVisualStyleBackColor = true;
            button9.Click += button_Click;
            // 
            // button10
            // 
            button10.Location = new Point(110, 178);
            button10.Name = "button10";
            button10.Size = new Size(34, 23);
            button10.TabIndex = 9;
            button10.Text = "9";
            button10.UseVisualStyleBackColor = true;
            button10.Click += button_Click;
            // 
            // button11
            // 
            button11.Location = new Point(70, 295);
            button11.Name = "button11";
            button11.Size = new Size(34, 23);
            button11.TabIndex = 10;
            button11.Text = "0";
            button11.UseVisualStyleBackColor = true;
            button11.Click += button_Click;
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 20F);
            textBox1.Location = new Point(30, 49);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(232, 43);
            textBox1.TabIndex = 11;
            // 
            // button12
            // 
            button12.Location = new Point(150, 295);
            button12.Name = "button12";
            button12.Size = new Size(34, 23);
            button12.TabIndex = 12;
            button12.Text = "=";
            button12.UseVisualStyleBackColor = true;
            button12.Click += equals_Click;
            // 
            // button13
            // 
            button13.Location = new Point(150, 256);
            button13.Name = "button13";
            button13.Size = new Size(34, 23);
            button13.TabIndex = 13;
            button13.Text = "+";
            button13.UseVisualStyleBackColor = true;
            button13.Click += operator_Click;
            // 
            // button14
            // 
            button14.Location = new Point(150, 216);
            button14.Name = "button14";
            button14.Size = new Size(34, 23);
            button14.TabIndex = 14;
            button14.Text = "-";
            button14.UseVisualStyleBackColor = true;
            button14.Click += operator_Click;
            // 
            // button15
            // 
            button15.Location = new Point(150, 178);
            button15.Name = "button15";
            button15.Size = new Size(34, 23);
            button15.TabIndex = 15;
            button15.Text = "*";
            button15.UseVisualStyleBackColor = true;
            button15.Click += operator_Click;
            // 
            // button16
            // 
            button16.Location = new Point(150, 140);
            button16.Name = "button16";
            button16.Size = new Size(34, 23);
            button16.TabIndex = 16;
            button16.Text = "/";
            button16.UseVisualStyleBackColor = true;
            button16.Click += operator_Click;
            // 
            // button17
            // 
            button17.Location = new Point(30, 140);
            button17.Name = "button17";
            button17.Size = new Size(34, 23);
            button17.TabIndex = 17;
            button17.Text = "C";
            button17.UseVisualStyleBackColor = true;
            button17.Click += clear_Click;
            // 
            // button18
            // 
            button18.Location = new Point(70, 140);
            button18.Name = "button18";
            button18.Size = new Size(34, 23);
            button18.TabIndex = 18;
            button18.Text = "E";
            button18.UseVisualStyleBackColor = true;
            button18.Click += backspace_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(298, 385);
            Controls.Add(button18);
            Controls.Add(button17);
            Controls.Add(button16);
            Controls.Add(button15);
            Controls.Add(button14);
            Controls.Add(button13);
            Controls.Add(button12);
            Controls.Add(textBox1);
            Controls.Add(button11);
            Controls.Add(button10);
            Controls.Add(button9);
            Controls.Add(button8);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button button9;
        private Button button10;
        private Button button11;
        private TextBox textBox1;
        private Button button12;
        private Button button13;
        private Button button14;
        private Button button15;
        private Button button16;
        private Button button17;
        private Button button18;
    }
}
