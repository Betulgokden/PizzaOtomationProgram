namespace PizzaOtomationProgram
{
    public partial class Form1 : Form
    {
        int siparisSayisi = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lstPizzalar.Items.Add("American Hot");
            lstPizzalar.Items.Add("Calypso");
            lstPizzalar.Items.Add("Turkish");
            lstPizzalar.Items.Add("Pizza İtaliano");
            lstPizzalar.Items.Add("Extravaganza");

            {
                // ComboBox'ın ilk öğesini (0. indeks) otomatik seçer
                if (cmbEbat.Items.Count > 0)
                {
                    cmbEbat.SelectedIndex = 0;
                }
            }
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnSiparisVer_Click(object sender, EventArgs e)
        {
            // 1. ADIM: PİZZA SEÇİM KONTROLÜ
            if (cmbEbat.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen önce bir pizza ebatı seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Hata varsa burada durur, aşağıya geçmez.
            }

            // 2. ADIM: ADET KONTROLÜ
            int adet;
            if (string.IsNullOrWhiteSpace(txbAdet.Text))
            {
                adet = 1; // Boş bırakıldıysa 1 adet say.
            }
            else if (!int.TryParse(txbAdet.Text, out adet) || adet <= 0)
            {
                MessageBox.Show("Lütfen adet kısmına geçerli bir sayı giriniz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // Hatalı girişte durur.
            }

            // 3. ADIM: SİPARİŞİ YENİ LİSTEYE (lstSiparisEdilenPizzalar) EKLEME
            // Burada ebat ve adet bilgisini birleştirip yeni listeye gönderiyoruz.
            string siparisSatiri = $"{cmbEbat.SelectedItem} Boy Pizza - ({adet} Adet)";
            lstSiparisEdilenPizzalar.Items.Add(siparisSatiri);

            // 4. ADIM: TOPLAM SİPARİŞ SAYISINI GÜNCELLEME
            // Global değişkenin olan siparisSayisi'nı adet kadar artırıyoruz.
            siparisSayisi += adet;
            txbToplam.Text = siparisSayisi.ToString();

            // 5. ADIM: EKRANI TEMİZLEME (Yeni sipariş için hazırlık)
            // Sipariş verildiği için adet kutusunu ve seçimleri sıfırlıyoruz.
            txbAdet.Clear();          // Adet kutusunu boşaltır
            cmbEbat.SelectedIndex = 0; // İsteğine göre ilk ebatı tekrar seçili yapar

            // Eğer malzemeleri (CheckBox) de temizlemek istersen şu döngüyü kullanabilirsin:
            foreach (Control item in this.Controls)
            {
                if (item is CheckBox)
                {
                    ((CheckBox)item).Checked = false;
                }
            }
        }

        private void btnSecimKaldır_Click(object sender, EventArgs e)
        {
            // Listbox içindeki mavi seçili (highlighted) alanı temizler.
            // Veriler silinmez, sadece seçim kalkar.
            lstPizzalar.ClearSelected();

            // 2. ComboBox seçimini tamamen kaldırır
            cmbEbat.SelectedIndex = -1;

            // NOT: Eğer seçim kalkmasın, ilk öğeye dönsün dersen:
            // cmbEbat.SelectedIndex = 0;
        }
    }
    }
