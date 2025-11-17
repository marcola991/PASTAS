namespace CadastroDeAluno_Omar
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btn_exi = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.txt_cur = new System.Windows.Forms.TextBox();
            this.txt_alu = new System.Windows.Forms.TextBox();
            this.msk_cpf = new System.Windows.Forms.MaskedTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_idad = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(72, 59);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(38, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Curso";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(71, 100);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(39, 15);
            this.label2.TabIndex = 1;
            this.label2.Text = "Aluno";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(71, 143);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(28, 15);
            this.label3.TabIndex = 2;
            this.label3.Text = "CPF";
            // 
            // btn_exi
            // 
            this.btn_exi.Location = new System.Drawing.Point(256, 59);
            this.btn_exi.Name = "btn_exi";
            this.btn_exi.Size = new System.Drawing.Size(84, 23);
            this.btn_exi.TabIndex = 3;
            this.btn_exi.Text = "Exibir dados";
            this.btn_exi.UseVisualStyleBackColor = true;
            this.btn_exi.Click += new System.EventHandler(this.btn_exi_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(256, 100);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(84, 23);
            this.button2.TabIndex = 4;
            this.button2.Text = "Inserir dados";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // txt_cur
            // 
            this.txt_cur.Location = new System.Drawing.Point(115, 55);
            this.txt_cur.Name = "txt_cur";
            this.txt_cur.Size = new System.Drawing.Size(100, 23);
            this.txt_cur.TabIndex = 6;
            // 
            // txt_alu
            // 
            this.txt_alu.Location = new System.Drawing.Point(115, 97);
            this.txt_alu.Name = "txt_alu";
            this.txt_alu.Size = new System.Drawing.Size(100, 23);
            this.txt_alu.TabIndex = 7;
            // 
            // msk_cpf
            // 
            this.msk_cpf.Location = new System.Drawing.Point(115, 140);
            this.msk_cpf.Mask = "000,000,000-00";
            this.msk_cpf.Name = "msk_cpf";
            this.msk_cpf.Size = new System.Drawing.Size(100, 23);
            this.msk_cpf.TabIndex = 8;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(71, 183);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(36, 15);
            this.label4.TabIndex = 9;
            this.label4.Text = "Idade";
            // 
            // txt_idad
            // 
            this.txt_idad.Location = new System.Drawing.Point(115, 180);
            this.txt_idad.Name = "txt_idad";
            this.txt_idad.Size = new System.Drawing.Size(100, 23);
            this.txt_idad.TabIndex = 10;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txt_idad);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.msk_cpf);
            this.Controls.Add(this.txt_alu);
            this.Controls.Add(this.txt_cur);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.btn_exi);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Button btn_exi;
        private Button button2;
        private TextBox txt_cur;
        private TextBox txt_alu;
        private MaskedTextBox msk_cpf;
        private Label label4;
        private TextBox txt_idad;
    }
}