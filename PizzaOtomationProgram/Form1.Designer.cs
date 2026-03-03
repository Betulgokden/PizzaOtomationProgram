namespace PizzaOtomationProgram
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
            panel1 = new Panel();
            label1 = new Label();
            lblEbat = new Label();
            cmbEbat = new ComboBox();
            lstPizzalar = new ListBox();
            rdbKenar1 = new RadioButton();
            rdbKenar2 = new RadioButton();
            lblMalzemeler = new Label();
            chbDanaJambon = new CheckBox();
            chbSosis = new CheckBox();
            chbMısır = new CheckBox();
            chbAncuez = new CheckBox();
            chbZeytin = new CheckBox();
            chbSalam = new CheckBox();
            chbSucuk = new CheckBox();
            chbMantar = new CheckBox();
            chbTonBaligi = new CheckBox();
            chbPeynir = new CheckBox();
            lblAdet = new Label();
            lblToplam = new Label();
            txbAdet = new TextBox();
            txbToplam = new TextBox();
            btnKapat = new Button();
            btnSiparisVer = new Button();
            btnSecimKaldır = new Button();
            lstSiparisEdilenPizzalar = new ListBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Red;
            panel1.Controls.Add(label1);
            panel1.Location = new Point(2, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(440, 77);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label1.Location = new Point(88, 25);
            label1.Name = "label1";
            label1.Size = new Size(225, 30);
            label1.TabIndex = 1;
            label1.Text = "PİZZA SİPARİŞ EKRANI";
            // 
            // lblEbat
            // 
            lblEbat.AutoSize = true;
            lblEbat.Location = new Point(51, 97);
            lblEbat.Name = "lblEbat";
            lblEbat.Size = new Size(33, 15);
            lblEbat.TabIndex = 1;
            lblEbat.Text = "Ebat:";
            // 
            // cmbEbat
            // 
            cmbEbat.FormattingEnabled = true;
            cmbEbat.Items.AddRange(new object[] { "1CM", "2CM", "4CM", "8CM" });
            cmbEbat.Location = new Point(90, 94);
            cmbEbat.Name = "cmbEbat";
            cmbEbat.Size = new Size(225, 23);
            cmbEbat.TabIndex = 2;
            // 
            // lstPizzalar
            // 
            lstPizzalar.FormattingEnabled = true;
            lstPizzalar.Location = new Point(23, 123);
            lstPizzalar.Name = "lstPizzalar";
            lstPizzalar.Size = new Size(225, 94);
            lstPizzalar.TabIndex = 3;
            // 
            // rdbKenar1
            // 
            rdbKenar1.AutoSize = true;
            rdbKenar1.Location = new Point(90, 232);
            rdbKenar1.Name = "rdbKenar1";
            rdbKenar1.Size = new Size(80, 19);
            rdbKenar1.TabIndex = 4;
            rdbKenar1.TabStop = true;
            rdbKenar1.Text = "İnce Kenar";
            rdbKenar1.UseVisualStyleBackColor = true;
            // 
            // rdbKenar2
            // 
            rdbKenar2.AutoSize = true;
            rdbKenar2.Location = new Point(231, 232);
            rdbKenar2.Name = "rdbKenar2";
            rdbKenar2.Size = new Size(84, 19);
            rdbKenar2.TabIndex = 5;
            rdbKenar2.TabStop = true;
            rdbKenar2.Text = "Kalın Kenar";
            rdbKenar2.UseVisualStyleBackColor = true;
            // 
            // lblMalzemeler
            // 
            lblMalzemeler.Location = new Point(90, 267);
            lblMalzemeler.Name = "lblMalzemeler";
            lblMalzemeler.Size = new Size(225, 153);
            lblMalzemeler.TabIndex = 6;
            lblMalzemeler.Text = "Malzemeler";
            // 
            // chbDanaJambon
            // 
            chbDanaJambon.AutoSize = true;
            chbDanaJambon.Location = new Point(102, 296);
            chbDanaJambon.Name = "chbDanaJambon";
            chbDanaJambon.Size = new Size(98, 19);
            chbDanaJambon.TabIndex = 7;
            chbDanaJambon.Text = "Dana Jambon";
            chbDanaJambon.UseVisualStyleBackColor = true;
            // 
            // chbSosis
            // 
            chbSosis.AutoSize = true;
            chbSosis.Location = new Point(102, 321);
            chbSosis.Name = "chbSosis";
            chbSosis.Size = new Size(52, 19);
            chbSosis.TabIndex = 8;
            chbSosis.Text = "Sosis";
            chbSosis.UseVisualStyleBackColor = true;
            // 
            // chbMısır
            // 
            chbMısır.AutoSize = true;
            chbMısır.Location = new Point(102, 346);
            chbMısır.Name = "chbMısır";
            chbMısır.Size = new Size(52, 19);
            chbMısır.TabIndex = 9;
            chbMısır.Text = "Mısır";
            chbMısır.UseVisualStyleBackColor = true;
            // 
            // chbAncuez
            // 
            chbAncuez.AutoSize = true;
            chbAncuez.Location = new Point(102, 371);
            chbAncuez.Name = "chbAncuez";
            chbAncuez.Size = new Size(65, 19);
            chbAncuez.TabIndex = 10;
            chbAncuez.Text = "Ançuez";
            chbAncuez.UseVisualStyleBackColor = true;
            // 
            // chbZeytin
            // 
            chbZeytin.AutoSize = true;
            chbZeytin.Location = new Point(102, 396);
            chbZeytin.Name = "chbZeytin";
            chbZeytin.Size = new Size(59, 19);
            chbZeytin.TabIndex = 11;
            chbZeytin.Text = "Zeytin";
            chbZeytin.UseVisualStyleBackColor = true;
            // 
            // chbSalam
            // 
            chbSalam.AutoSize = true;
            chbSalam.Location = new Point(210, 297);
            chbSalam.Name = "chbSalam";
            chbSalam.Size = new Size(58, 19);
            chbSalam.TabIndex = 12;
            chbSalam.Text = "Salam";
            chbSalam.UseVisualStyleBackColor = true;
            // 
            // chbSucuk
            // 
            chbSucuk.AutoSize = true;
            chbSucuk.Location = new Point(210, 321);
            chbSucuk.Name = "chbSucuk";
            chbSucuk.Size = new Size(58, 19);
            chbSucuk.TabIndex = 13;
            chbSucuk.Text = "Sucuk";
            chbSucuk.UseVisualStyleBackColor = true;
            // 
            // chbMantar
            // 
            chbMantar.AutoSize = true;
            chbMantar.Location = new Point(210, 346);
            chbMantar.Name = "chbMantar";
            chbMantar.Size = new Size(64, 19);
            chbMantar.TabIndex = 14;
            chbMantar.Text = "Mantar";
            chbMantar.UseVisualStyleBackColor = true;
            // 
            // chbTonBaligi
            // 
            chbTonBaligi.AutoSize = true;
            chbTonBaligi.Location = new Point(210, 371);
            chbTonBaligi.Name = "chbTonBaligi";
            chbTonBaligi.Size = new Size(78, 19);
            chbTonBaligi.TabIndex = 15;
            chbTonBaligi.Text = "Ton Balığı";
            chbTonBaligi.UseVisualStyleBackColor = true;
            // 
            // chbPeynir
            // 
            chbPeynir.AutoSize = true;
            chbPeynir.Location = new Point(210, 396);
            chbPeynir.Name = "chbPeynir";
            chbPeynir.Size = new Size(59, 19);
            chbPeynir.TabIndex = 16;
            chbPeynir.Text = "Peynir";
            chbPeynir.UseVisualStyleBackColor = true;
            // 
            // lblAdet
            // 
            lblAdet.AutoSize = true;
            lblAdet.Location = new Point(51, 439);
            lblAdet.Name = "lblAdet";
            lblAdet.Size = new Size(35, 15);
            lblAdet.TabIndex = 17;
            lblAdet.Text = "Adet:";
            // 
            // lblToplam
            // 
            lblToplam.AutoSize = true;
            lblToplam.Location = new Point(198, 439);
            lblToplam.Name = "lblToplam";
            lblToplam.Size = new Size(50, 15);
            lblToplam.TabIndex = 18;
            lblToplam.Text = "Toplam:";
            // 
            // txbAdet
            // 
            txbAdet.Location = new Point(92, 436);
            txbAdet.Name = "txbAdet";
            txbAdet.Size = new Size(100, 23);
            txbAdet.TabIndex = 19;
            // 
            // txbToplam
            // 
            txbToplam.Location = new Point(254, 436);
            txbToplam.Name = "txbToplam";
            txbToplam.Size = new Size(100, 23);
            txbToplam.TabIndex = 20;
            // 
            // btnKapat
            // 
            btnKapat.Location = new Point(152, 474);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(96, 23);
            btnKapat.TabIndex = 21;
            btnKapat.Text = "Kapat";
            btnKapat.UseVisualStyleBackColor = true;
            btnKapat.Click += btnKapat_Click;
            // 
            // btnSiparisVer
            // 
            btnSiparisVer.Location = new Point(254, 474);
            btnSiparisVer.Name = "btnSiparisVer";
            btnSiparisVer.Size = new Size(100, 23);
            btnSiparisVer.TabIndex = 22;
            btnSiparisVer.Text = "Sipariş Ver";
            btnSiparisVer.UseVisualStyleBackColor = true;
            btnSiparisVer.Click += btnSiparisVer_Click;
            // 
            // btnSecimKaldır
            // 
            btnSecimKaldır.Location = new Point(254, 512);
            btnSecimKaldır.Name = "btnSecimKaldır";
            btnSecimKaldır.Size = new Size(100, 23);
            btnSecimKaldır.TabIndex = 23;
            btnSecimKaldır.Text = "Seçimleri Kaldır";
            btnSecimKaldır.UseVisualStyleBackColor = true;
            btnSecimKaldır.Click += btnSecimKaldır_Click;
            // 
            // lstSiparisEdilenPizzalar
            // 
            lstSiparisEdilenPizzalar.FormattingEnabled = true;
            lstSiparisEdilenPizzalar.Location = new Point(254, 123);
            lstSiparisEdilenPizzalar.Name = "lstSiparisEdilenPizzalar";
            lstSiparisEdilenPizzalar.Size = new Size(167, 94);
            lstSiparisEdilenPizzalar.TabIndex = 24;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(444, 547);
            Controls.Add(lstSiparisEdilenPizzalar);
            Controls.Add(btnSecimKaldır);
            Controls.Add(btnSiparisVer);
            Controls.Add(btnKapat);
            Controls.Add(txbToplam);
            Controls.Add(txbAdet);
            Controls.Add(lblToplam);
            Controls.Add(lblAdet);
            Controls.Add(chbPeynir);
            Controls.Add(chbTonBaligi);
            Controls.Add(chbMantar);
            Controls.Add(chbSucuk);
            Controls.Add(chbSalam);
            Controls.Add(chbZeytin);
            Controls.Add(chbAncuez);
            Controls.Add(chbMısır);
            Controls.Add(chbSosis);
            Controls.Add(chbDanaJambon);
            Controls.Add(lblMalzemeler);
            Controls.Add(rdbKenar2);
            Controls.Add(rdbKenar1);
            Controls.Add(lstPizzalar);
            Controls.Add(cmbEbat);
            Controls.Add(lblEbat);
            Controls.Add(panel1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "                                                     PİZZA";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label lblEbat;
        private ComboBox cmbEbat;
        private ListBox lstPizzalar;
        private RadioButton rdbKenar1;
        private RadioButton rdbKenar2;
        private Label lblMalzemeler;
        private CheckBox chbDanaJambon;
        private CheckBox chbSosis;
        private CheckBox chbMısır;
        private CheckBox chbAncuez;
        private CheckBox chbZeytin;
        private CheckBox chbSalam;
        private CheckBox chbSucuk;
        private CheckBox chbMantar;
        private CheckBox chbTonBaligi;
        private CheckBox chbPeynir;
        private Label lblAdet;
        private Label lblToplam;
        private TextBox txbAdet;
        private TextBox txbToplam;
        private Button btnKapat;
        private Button btnSiparisVer;
        private Button btnSecimKaldır;
        private ListBox lstSiparisEdilenPizzalar;
    }
}
