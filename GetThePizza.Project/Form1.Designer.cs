namespace GetThePizza.Project
{
    partial class pizzaForm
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
            ebat = new Label();
            pizzaTipi = new ListBox();
            hamurTipi1 = new RadioButton();
            hamurTipi2 = new RadioButton();
            malzemeler = new Label();
            danaJambon = new CheckBox();
            salam = new CheckBox();
            sosis = new CheckBox();
            sucuk = new CheckBox();
            mısır = new CheckBox();
            mantar = new CheckBox();
            ancuez = new CheckBox();
            tonBaligi = new CheckBox();
            zeytin = new CheckBox();
            peynir = new CheckBox();
            adet = new Label();
            toplam = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            btnkapat = new Button();
            btnsiparisVer = new Button();
            ebatSecimi = new ComboBox();
            panel1 = new Panel();
            lblPizzaSiparis = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // ebat
            // 
            ebat.AutoSize = true;
            ebat.Location = new Point(58, 76);
            ebat.Name = "ebat";
            ebat.Size = new Size(36, 15);
            ebat.TabIndex = 0;
            ebat.Text = "Ebat :";
            // 
            // pizzaTipi
            // 
            pizzaTipi.FormattingEnabled = true;
            pizzaTipi.Items.AddRange(new object[] { "American Hot", "Calypso", "Turkish", "Pizza Italiano", "Extravaganzza" });
            pizzaTipi.Location = new Point(102, 102);
            pizzaTipi.Name = "pizzaTipi";
            pizzaTipi.Size = new Size(208, 79);
            pizzaTipi.TabIndex = 1;
            // 
            // hamurTipi1
            // 
            hamurTipi1.AutoSize = true;
            hamurTipi1.Location = new Point(101, 187);
            hamurTipi1.Name = "hamurTipi1";
            hamurTipi1.Size = new Size(80, 19);
            hamurTipi1.TabIndex = 3;
            hamurTipi1.TabStop = true;
            hamurTipi1.Text = "İnce Kenar";
            hamurTipi1.UseVisualStyleBackColor = true;
            // 
            // hamurTipi2
            // 
            hamurTipi2.AutoSize = true;
            hamurTipi2.Location = new Point(230, 187);
            hamurTipi2.Name = "hamurTipi2";
            hamurTipi2.Size = new Size(84, 19);
            hamurTipi2.TabIndex = 4;
            hamurTipi2.TabStop = true;
            hamurTipi2.Text = "Kalın Kenar";
            hamurTipi2.UseVisualStyleBackColor = true;
            // 
            // malzemeler
            // 
            malzemeler.BorderStyle = BorderStyle.FixedSingle;
            malzemeler.Location = new Point(103, 233);
            malzemeler.Name = "malzemeler";
            malzemeler.Size = new Size(211, 153);
            malzemeler.TabIndex = 5;
            malzemeler.Text = "Malzemeler";
            // 
            // danaJambon
            // 
            danaJambon.AutoSize = true;
            danaJambon.Location = new Point(116, 256);
            danaJambon.Name = "danaJambon";
            danaJambon.Size = new Size(98, 19);
            danaJambon.TabIndex = 6;
            danaJambon.Text = "Dana Jambon";
            danaJambon.UseVisualStyleBackColor = true;
            // 
            // salam
            // 
            salam.AutoSize = true;
            salam.Location = new Point(226, 256);
            salam.Name = "salam";
            salam.Size = new Size(58, 19);
            salam.TabIndex = 7;
            salam.Text = "Salam";
            salam.UseVisualStyleBackColor = true;
            // 
            // sosis
            // 
            sosis.AutoSize = true;
            sosis.Location = new Point(116, 281);
            sosis.Name = "sosis";
            sosis.Size = new Size(52, 19);
            sosis.TabIndex = 8;
            sosis.Text = "Sosis";
            sosis.UseVisualStyleBackColor = true;
            // 
            // sucuk
            // 
            sucuk.AutoSize = true;
            sucuk.Location = new Point(225, 281);
            sucuk.Name = "sucuk";
            sucuk.Size = new Size(58, 19);
            sucuk.TabIndex = 9;
            sucuk.Text = "Sucuk";
            sucuk.UseVisualStyleBackColor = true;
            // 
            // mısır
            // 
            mısır.AutoSize = true;
            mısır.Location = new Point(116, 306);
            mısır.Name = "mısır";
            mısır.Size = new Size(52, 19);
            mısır.TabIndex = 10;
            mısır.Text = "Mısır";
            mısır.UseVisualStyleBackColor = true;
            // 
            // mantar
            // 
            mantar.AutoSize = true;
            mantar.Location = new Point(225, 306);
            mantar.Name = "mantar";
            mantar.Size = new Size(64, 19);
            mantar.TabIndex = 11;
            mantar.Text = "Mantar";
            mantar.UseVisualStyleBackColor = true;
            // 
            // ancuez
            // 
            ancuez.AutoSize = true;
            ancuez.Location = new Point(116, 331);
            ancuez.Name = "ancuez";
            ancuez.Size = new Size(65, 19);
            ancuez.TabIndex = 12;
            ancuez.Text = "Ançuez";
            ancuez.UseVisualStyleBackColor = true;
            // 
            // tonBaligi
            // 
            tonBaligi.AutoSize = true;
            tonBaligi.Location = new Point(225, 331);
            tonBaligi.Name = "tonBaligi";
            tonBaligi.Size = new Size(78, 19);
            tonBaligi.TabIndex = 13;
            tonBaligi.Text = "Ton Balığı";
            tonBaligi.UseVisualStyleBackColor = true;
            // 
            // zeytin
            // 
            zeytin.AutoSize = true;
            zeytin.Location = new Point(116, 356);
            zeytin.Name = "zeytin";
            zeytin.Size = new Size(59, 19);
            zeytin.TabIndex = 14;
            zeytin.Text = "Zeytin";
            zeytin.UseVisualStyleBackColor = true;
            // 
            // peynir
            // 
            peynir.AutoSize = true;
            peynir.Location = new Point(225, 356);
            peynir.Name = "peynir";
            peynir.Size = new Size(59, 19);
            peynir.TabIndex = 15;
            peynir.Text = "Peynir";
            peynir.UseVisualStyleBackColor = true;
            // 
            // adet
            // 
            adet.AutoSize = true;
            adet.Location = new Point(56, 403);
            adet.Name = "adet";
            adet.Size = new Size(38, 15);
            adet.TabIndex = 16;
            adet.Text = "Adet :";
            // 
            // toplam
            // 
            toplam.AutoSize = true;
            toplam.Location = new Point(173, 403);
            toplam.Name = "toplam";
            toplam.Size = new Size(53, 15);
            toplam.TabIndex = 17;
            toplam.Text = "Toplam :";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(103, 398);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(65, 23);
            textBox1.TabIndex = 18;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(226, 398);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(88, 23);
            textBox2.TabIndex = 19;
            // 
            // btnkapat
            // 
            btnkapat.Location = new Point(144, 427);
            btnkapat.Name = "btnkapat";
            btnkapat.Size = new Size(79, 28);
            btnkapat.TabIndex = 20;
            btnkapat.Text = "Kapat";
            btnkapat.UseVisualStyleBackColor = true;
            btnkapat.Click += btnkapat_Click_1;
            // 
            // btnsiparisVer
            // 
            btnsiparisVer.Location = new Point(226, 427);
            btnsiparisVer.Name = "btnsiparisVer";
            btnsiparisVer.Size = new Size(88, 28);
            btnsiparisVer.TabIndex = 21;
            btnsiparisVer.Text = "Sipariş Ver";
            btnsiparisVer.UseVisualStyleBackColor = true;
            btnsiparisVer.Click += btnsiparisVer_Click_1;
            // 
            // ebatSecimi
            // 
            ebatSecimi.DropDownStyle = ComboBoxStyle.DropDownList;
            ebatSecimi.FormattingEnabled = true;
            ebatSecimi.Items.AddRange(new object[] { "Küçük boy : 8-10 inç (6 dilim)", "Orta boy : 12 inç (8 dilim)", "Büyük boy : 14-16 inç (10 dilim)", "Ekstra Büyük : 16-18 inç (12 veya daha fazla dilim)" });
            ebatSecimi.Location = new Point(100, 73);
            ebatSecimi.Name = "ebatSecimi";
            ebatSecimi.Size = new Size(210, 23);
            ebatSecimi.TabIndex = 22;
            // 
            // panel1
            // 
            panel1.BackColor = Color.IndianRed;
            panel1.Controls.Add(lblPizzaSiparis);
            panel1.Location = new Point(2, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(403, 55);
            panel1.TabIndex = 23;
            // 
            // lblPizzaSiparis
            // 
            lblPizzaSiparis.AutoSize = true;
            lblPizzaSiparis.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblPizzaSiparis.Location = new Point(66, 8);
            lblPizzaSiparis.Name = "lblPizzaSiparis";
            lblPizzaSiparis.Size = new Size(276, 32);
            lblPizzaSiparis.TabIndex = 24;
            lblPizzaSiparis.Text = "PİZZA SİPARİŞ EKRANI";
            // 
            // pizzaForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(405, 510);
            Controls.Add(panel1);
            Controls.Add(ebatSecimi);
            Controls.Add(btnsiparisVer);
            Controls.Add(btnkapat);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(toplam);
            Controls.Add(adet);
            Controls.Add(peynir);
            Controls.Add(zeytin);
            Controls.Add(tonBaligi);
            Controls.Add(ancuez);
            Controls.Add(mantar);
            Controls.Add(mısır);
            Controls.Add(sucuk);
            Controls.Add(sosis);
            Controls.Add(salam);
            Controls.Add(danaJambon);
            Controls.Add(malzemeler);
            Controls.Add(hamurTipi2);
            Controls.Add(hamurTipi1);
            Controls.Add(pizzaTipi);
            Controls.Add(ebat);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "pizzaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "                                                  PİZZA";
            MouseClick += pizzaForm_MouseClick;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label ebat;
        private ListBox pizzaTipi;
        private RadioButton hamurTipi1;
        private RadioButton hamurTipi2;
        private Label malzemeler;
        private CheckBox danaJambon;
        private CheckBox salam;
        private CheckBox sosis;
        private CheckBox sucuk;
        private CheckBox mısır;
        private CheckBox mantar;
        private CheckBox ancuez;
        private CheckBox tonBaligi;
        private CheckBox zeytin;
        private CheckBox peynir;
        private Label adet;
        private Label toplam;
        private TextBox textBox1;
        private TextBox textBox2;
        private Button btnkapat;
        private Button btnsiparisVer;
        private ComboBox ebatSecimi;
        private Panel panel1;
        private Label lblPizzaSiparis;
    }
}
