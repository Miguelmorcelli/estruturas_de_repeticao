namespace ProjetoEstruturasEmAcao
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
            btnCalcular = new Button();
            listBox1 = new ListBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            txtValor1 = new TextBox();
            txtValor2 = new TextBox();
            lblValor = new Label();
            lblValor2 = new Label();
            SuspendLayout();
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(142, 245);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(134, 23);
            btnCalcular.TabIndex = 0;
            btnCalcular.Text = "Calcular Quadrados";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(300, 96);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(240, 214);
            listBox1.TabIndex = 1;
            // 
            // button1
            // 
            button1.Location = new Point(22, 147);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 2;
            button1.Text = "Tabuada";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(22, 195);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 3;
            button2.Text = "Fatorial";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(22, 245);
            button3.Name = "button3";
            button3.Size = new Size(95, 23);
            button3.TabIndex = 4;
            button3.Text = "porcentagem";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new Point(140, 147);
            button4.Name = "button4";
            button4.Size = new Size(121, 23);
            button4.TabIndex = 5;
            button4.Text = "Validação da senha";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.Location = new Point(140, 195);
            button5.Name = "button5";
            button5.Size = new Size(136, 23);
            button5.TabIndex = 6;
            button5.Text = "Números primos";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // txtValor1
            // 
            txtValor1.Location = new Point(136, 51);
            txtValor1.Name = "txtValor1";
            txtValor1.Size = new Size(100, 23);
            txtValor1.TabIndex = 7;
            // 
            // txtValor2
            // 
            txtValor2.Location = new Point(140, 99);
            txtValor2.Name = "txtValor2";
            txtValor2.Size = new Size(100, 23);
            txtValor2.TabIndex = 8;
            // 
            // lblValor
            // 
            lblValor.AutoSize = true;
            lblValor.Location = new Point(22, 59);
            lblValor.Name = "lblValor";
            lblValor.Size = new Size(91, 15);
            lblValor.TabIndex = 9;
            lblValor.Text = "Digite um valor:";
            // 
            // lblValor2
            // 
            lblValor2.AutoSize = true;
            lblValor2.Location = new Point(26, 107);
            lblValor2.Name = "lblValor2";
            lblValor2.Size = new Size(84, 15);
            lblValor2.TabIndex = 10;
            lblValor2.Text = "Digite a senha:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblValor2);
            Controls.Add(lblValor);
            Controls.Add(txtValor2);
            Controls.Add(txtValor1);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(listBox1);
            Controls.Add(btnCalcular);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCalcular;
        private ListBox listBox1;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private TextBox txtValor1;
        private TextBox txtValor2;
        private Label lblValor;
        private Label lblValor2;
    }
}
