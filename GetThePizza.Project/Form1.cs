namespace GetThePizza.Project
{
    public partial class pizzaForm : Form
    {
        public pizzaForm()
        {
            InitializeComponent();
            ebatSecimi.DropDownWidth = 275;
            // pizzaTipi isimli ComboBox'ın ilk elemanını seçer
            if (pizzaTipi.Items.Count > 0)
                if (ebatSecimi.Items.Count > 0)
                {
                    pizzaTipi.SelectedIndex = 0;
                    ebatSecimi.SelectedIndex = 0;
                }

            // Form açıldığında 'Küçük Boy' varsayılan olarak seçili gelsin:
            hamurTipi1.Checked = true;

            // ComboBox ayarını da buraya eklemiştik:
            if (pizzaTipi.Items.Count > 0)
            {
                pizzaTipi.SelectedIndex = 0;
            }
        }

        private void pizzaForm_MouseClick(object sender, MouseEventArgs e)
        {
            pizzaTipi.SelectedIndex = -1; // Seçimi temizler
            this.ActiveControl = null;     // Odağı ListBox'tan çekip forma verir
            ebatSecimi.SelectedIndex = -1; // Seçimi temizler
            this.ActiveControl = null;     // Odağı ComboBox'tan çekip forma verir


        }

        private void btnkapat_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnsiparisVer_Click_1(object sender, EventArgs e)
        {
            {

                // 1. Önce malzemeleri kontrol edelim
                bool malzemeVarMi = false;

                // Formdaki tüm kontrolleri tara
                foreach (Control ctrl in this.Controls)
                {
                    // Eğer kontrol bir CheckBox ise ve işaretlenmişse
                    if (ctrl is CheckBox && ((CheckBox)ctrl).Checked)
                    {
                        malzemeVarMi = true;
                        break; // Bir tane bulmamız yeterli, döngüden çık
                    }
                }

                // Eğer hiçbir CheckBox işaretlenmemişse
                if (malzemeVarMi == false)
                {
                    MessageBox.Show("Lütfen en az bir malzeme seçiniz!", "Eksik Malzeme", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; // Hata olduğu için siparişin devamını çalıştırma
                }              
            }


            // Eğer ComboBox'tan bir şey seçilmemişse (-1 ise) uyarı verelim
            if (pizzaTipi.SelectedIndex == -1)
                {
                    MessageBox.Show("Lütfen önce bir pizza seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    // Seçilen pizzanın adını alalım
                    string secilenPizza = pizzaTipi.SelectedItem.ToString();

                    // Ekrana şık bir onay kutusu çıkaralım
                    MessageBox.Show(secilenPizza + " siparişiniz başarıyla alındı ve malzemeleriniz eklendi.\nAfiyet olsun!",
                                    "Sipariş Onayı",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);

                    // Siparişten sonra formu temizleyelim (isteğe bağlı)
                    pizzaTipi.SelectedIndex = 0;
                    this.ActiveControl = null;


                }
            }
        }
    }
