namespace WinFormsApp1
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
            linkLabel1 = new LinkLabel();
            Aldo = new TextBox();
            tbAldo = new Button();
            button2 = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.Location = new Point(0, 0);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(60, 15);
            linkLabel1.TabIndex = 0;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "linkLabel1";
            // 
            // Aldo
            // 
            Aldo.Location = new Point(392, 97);
            Aldo.Name = "Aldo";
            Aldo.Size = new Size(125, 23);
            Aldo.TabIndex = 1;
            Aldo.Text = "Aldo";
            // 
            // tbAldo
            // 
            tbAldo.BackColor = Color.Cornsilk;
            tbAldo.ForeColor = Color.DarkGreen;
            tbAldo.Location = new Point(311, 161);
            tbAldo.Name = "tbAldo";
            tbAldo.Size = new Size(105, 41);
            tbAldo.TabIndex = 2;
            tbAldo.Text = "Aceptar";
            tbAldo.UseVisualStyleBackColor = false;
            tbAldo.Click += tbAldo_Click;
            // 
            // button2
            // 
            button2.ForeColor = Color.Coral;
            button2.Location = new Point(463, 161);
            button2.Name = "button2";
            button2.Size = new Size(96, 41);
            button2.TabIndex = 3;
            button2.Text = "Cancelar";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(321, 100);
            label1.Name = "label1";
            label1.Size = new Size(51, 15);
            label1.TabIndex = 4;
            label1.Text = "Nombre";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.CornflowerBlue;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(button2);
            Controls.Add(tbAldo);
            Controls.Add(Aldo);
            Controls.Add(linkLabel1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private LinkLabel linkLabel1;
        private TextBox Aldo;
        private Button tbAldo;
        private Button button2;
        private Label label1;
    }
}
