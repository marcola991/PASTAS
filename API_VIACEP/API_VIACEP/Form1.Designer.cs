namespace API_VIACEP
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            btn_bus = new Button();
            txt_cep = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txt_nom = new TextBox();
            txt_cid = new TextBox();
            txt_bair = new TextBox();
            txt_ddd = new TextBox();
            txt_estad = new TextBox();
            txt_rua = new TextBox();
            label7 = new Label();
            btn_sai = new Button();
            SuspendLayout();
            // 
            // btn_bus
            // 
            btn_bus.Location = new Point(302, 167);
            btn_bus.Name = "btn_bus";
            btn_bus.Size = new Size(75, 23);
            btn_bus.TabIndex = 2;
            btn_bus.Text = "Buscar";
            btn_bus.UseVisualStyleBackColor = true;
            btn_bus.Click += btn_bus_Click;
            // 
            // txt_cep
            // 
            txt_cep.Location = new Point(302, 24);
            txt_cep.Name = "txt_cep";
            txt_cep.Size = new Size(75, 23);
            txt_cep.TabIndex = 1;
            txt_cep.KeyDown += txt_cep_KeyDown;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(13, 26);
            label1.Name = "label1";
            label1.Size = new Size(40, 15);
            label1.TabIndex = 2;
            label1.Text = "Nome";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(13, 55);
            label2.Name = "label2";
            label2.Size = new Size(27, 15);
            label2.TabIndex = 3;
            label2.Text = "Rua";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(13, 84);
            label3.Name = "label3";
            label3.Size = new Size(38, 15);
            label3.TabIndex = 4;
            label3.Text = "Bairro";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(13, 113);
            label4.Name = "label4";
            label4.Size = new Size(44, 15);
            label4.TabIndex = 5;
            label4.Text = "Cidade";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(13, 142);
            label5.Name = "label5";
            label5.Size = new Size(42, 15);
            label5.TabIndex = 6;
            label5.Text = "Estado";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(13, 171);
            label6.Name = "label6";
            label6.Size = new Size(31, 15);
            label6.TabIndex = 7;
            label6.Text = "DDD";
            // 
            // txt_nom
            // 
            txt_nom.Location = new Point(72, 23);
            txt_nom.Name = "txt_nom";
            txt_nom.Size = new Size(171, 23);
            txt_nom.TabIndex = 4;
            // 
            // txt_cid
            // 
            txt_cid.Location = new Point(72, 110);
            txt_cid.Name = "txt_cid";
            txt_cid.Size = new Size(171, 23);
            txt_cid.TabIndex = 7;
            // 
            // txt_bair
            // 
            txt_bair.Location = new Point(72, 81);
            txt_bair.Name = "txt_bair";
            txt_bair.Size = new Size(171, 23);
            txt_bair.TabIndex = 6;
            // 
            // txt_ddd
            // 
            txt_ddd.Location = new Point(72, 168);
            txt_ddd.Name = "txt_ddd";
            txt_ddd.Size = new Size(28, 23);
            txt_ddd.TabIndex = 9;
            // 
            // txt_estad
            // 
            txt_estad.Location = new Point(72, 139);
            txt_estad.Name = "txt_estad";
            txt_estad.Size = new Size(28, 23);
            txt_estad.TabIndex = 8;
            // 
            // txt_rua
            // 
            txt_rua.Location = new Point(72, 52);
            txt_rua.Name = "txt_rua";
            txt_rua.Size = new Size(171, 23);
            txt_rua.TabIndex = 5;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(267, 27);
            label7.Name = "label7";
            label7.Size = new Size(28, 15);
            label7.TabIndex = 14;
            label7.Text = "CEP";
            // 
            // btn_sai
            // 
            btn_sai.Location = new Point(239, 167);
            btn_sai.Name = "btn_sai";
            btn_sai.Size = new Size(42, 23);
            btn_sai.TabIndex = 3;
            btn_sai.Text = "Sair";
            btn_sai.UseVisualStyleBackColor = true;
            btn_sai.Click += btn_sai_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(402, 223);
            Controls.Add(btn_sai);
            Controls.Add(label7);
            Controls.Add(txt_rua);
            Controls.Add(txt_estad);
            Controls.Add(txt_ddd);
            Controls.Add(txt_bair);
            Controls.Add(txt_cid);
            Controls.Add(txt_nom);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txt_cep);
            Controls.Add(btn_bus);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_bus;
        private TextBox txt_cep;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txt_nom;
        private TextBox txt_cid;
        private TextBox txt_bair;
        private TextBox txt_ddd;
        private TextBox txt_estad;
        private TextBox txt_rua;
        private Label label7;
        private Button btn_sai;
    }
}
