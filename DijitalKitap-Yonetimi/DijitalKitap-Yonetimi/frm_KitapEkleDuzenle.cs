using Microsoft.Data.Sqlite;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace DijitalKitap_Yonetimi
{
    public partial class frm_KitapEkleDuzenle : Form
    {
        private readonly int? _kitapId;
        private string _kapakResmiYolu;

        public frm_KitapEkleDuzenle()
        {
            InitializeComponent();

            btn_ResimSec.Click += btn_ResimSec_Click;
            btn_Kaydet.Click += btn_Kaydet_Click;
            btn_Iptal.Click += btn_Iptal_Click;
            cmb_Kategori.Items.AddRange(new object[] { "Roman", "Bilim", "Tarih", "Kişisel Gelişim", "Çocuk", "Diğer" });
        }

        public frm_KitapEkleDuzenle(int kitapId) : this()
        {
            _kitapId = kitapId;
            Text = "Kitap Düzenle";
        }

        private void grp_KitapBilgileri_Enter(object sender, EventArgs e)
        {

        }

        private void frm_KitapEkleDuzenle_Load(object sender, EventArgs e)
        {
            num_ToplamSayfa.Minimum = 1;
            num_ToplamSayfa.Maximum = 100000;

            if (_kitapId.HasValue)
                KitapBilgileriniYukle();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void KitapBilgileriniYukle()
        {
            try
            {
                using var baglanti = new SqliteConnection(Veritabani.BaglantiCumlesi);
                baglanti.Open();
                using var komut = new SqliteCommand("SELECT KitapAdi, YazarAdi, Kategori, ToplamSayfa, Yayinevi, KapakResmiYolu FROM Kitaplar WHERE Id = @id", baglanti);
                komut.Parameters.AddWithValue("@id", _kitapId.Value);
                using var okuyucu = komut.ExecuteReader();

                if (!okuyucu.Read())
                {
                    MessageBox.Show("Kitap bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Close();
                    return;
                }

                txt_KitapAdi.Text = okuyucu.GetString(0);
                txt_Yazar.Text = okuyucu.GetString(1);
                cmb_Kategori.Text = okuyucu.IsDBNull(2) ? "" : okuyucu.GetString(2);
                num_ToplamSayfa.Value = Math.Max(num_ToplamSayfa.Minimum, Math.Min(num_ToplamSayfa.Maximum, okuyucu.GetInt32(3)));
                txt_Yayinevi.Text = okuyucu.IsDBNull(4) ? "" : okuyucu.GetString(4);
                _kapakResmiYolu = okuyucu.IsDBNull(5) ? "" : okuyucu.GetString(5);
                KapakResminiGoster();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kitap bilgileri yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_ResimSec_Click(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Filter = "Resim dosyaları|*.jpg;*.jpeg;*.png;*.bmp|Tüm dosyalar|*.*",
                Title = "Kitap kapağı seç"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                _kapakResmiYolu = dialog.FileName;
                KapakResminiGoster();
            }
        }

        private void KapakResminiGoster()
        {
            if (string.IsNullOrWhiteSpace(_kapakResmiYolu) || !File.Exists(_kapakResmiYolu)) return;

            using var gecici = Image.FromFile(_kapakResmiYolu);
            pic_KapakResmi.Image?.Dispose();
            pic_KapakResmi.Image = new Bitmap(gecici);
            pic_KapakResmi.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void btn_Kaydet_Click(object sender, EventArgs e)
        {
            string kitapAdi = txt_KitapAdi.Text.Trim();
            string yazar = txt_Yazar.Text.Trim();

            if (string.IsNullOrWhiteSpace(kitapAdi) || string.IsNullOrWhiteSpace(yazar) || num_ToplamSayfa.Value < 1)
            {
                MessageBox.Show("Kitap adı, yazar ve toplam sayfa alanlarını doldurun.", "Eksik bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!AktifOturum.AdminMi())
            {
                MessageBox.Show("Bu işlem için admin yetkisi gerekir.", "Yetkisiz", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var baglanti = new SqliteConnection(Veritabani.BaglantiCumlesi);
                baglanti.Open();
                string sorgu = _kitapId.HasValue
                    ? "UPDATE Kitaplar SET KitapAdi=@ad, YazarAdi=@yazar, Kategori=@kategori, ToplamSayfa=@sayfa, Yayinevi=@yayinevi, KapakResmiYolu=@kapak WHERE Id=@id"
                    : "INSERT INTO Kitaplar (KitapAdi, YazarAdi, Kategori, ToplamSayfa, Yayinevi, KapakResmiYolu) VALUES (@ad, @yazar, @kategori, @sayfa, @yayinevi, @kapak)";

                using var komut = new SqliteCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@ad", kitapAdi);
                komut.Parameters.AddWithValue("@yazar", yazar);
                komut.Parameters.AddWithValue("@kategori", string.IsNullOrWhiteSpace(cmb_Kategori.Text) ? DBNull.Value : cmb_Kategori.Text.Trim());
                komut.Parameters.AddWithValue("@sayfa", (int)num_ToplamSayfa.Value);
                komut.Parameters.AddWithValue("@yayinevi", string.IsNullOrWhiteSpace(txt_Yayinevi.Text) ? DBNull.Value : txt_Yayinevi.Text.Trim());
                komut.Parameters.AddWithValue("@kapak", string.IsNullOrWhiteSpace(_kapakResmiYolu) ? DBNull.Value : _kapakResmiYolu);
                if (_kitapId.HasValue) komut.Parameters.AddWithValue("@id", _kitapId.Value);
                komut.ExecuteNonQuery();

                MessageBox.Show("Kitap başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kitap kaydedilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Iptal_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
