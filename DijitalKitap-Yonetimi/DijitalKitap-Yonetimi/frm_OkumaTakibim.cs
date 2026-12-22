using Microsoft.Data.Sqlite;
using System;
using System.Data;
using System.Windows.Forms;

namespace DijitalKitap_Yonetimi
{
    public partial class frm_OkumaTakibim : Form
    {
        public frm_OkumaTakibim()
        {
            InitializeComponent();
            Load += frm_OkumaTakibim_Load;
            txt_KitapAdiArama.TextChanged += FiltreDegisti;
            txt_YazarArama.TextChanged += FiltreDegisti;
            cmb_KategoriFiltre.SelectedIndexChanged += FiltreDegisti;
            cmb_DurumFiltre.SelectedIndexChanged += FiltreDegisti;
            btn_FiltreTemizle.Click += btn_FiltreTemizle_Click;
            btn_DetayGoster.Click += btn_DetayGoster_Click;
        }

        private void frm_OkumaTakibim_Load(object sender, EventArgs e)
        {
            cmb_DurumFiltre.Items.AddRange(new object[] { "Tümü", "Okunacak", "Okunuyor", "Tamamlandı" });
            cmb_DurumFiltre.SelectedIndex = 0;
            KategorileriYukle();
            KitaplariYukle();
        }

        private void KategorileriYukle()
        {
            try
            {
                using var baglanti = new SqliteConnection(Veritabani.BaglantiCumlesi);
                baglanti.Open();
                using var komut = new SqliteCommand("SELECT DISTINCT Kategori FROM Kitaplar WHERE Kategori IS NOT NULL AND Kategori <> '' ORDER BY Kategori", baglanti);
                using var okuyucu = komut.ExecuteReader();
                cmb_KategoriFiltre.Items.Clear();
                cmb_KategoriFiltre.Items.Add("Tümü");
                while (okuyucu.Read()) cmb_KategoriFiltre.Items.Add(okuyucu.GetString(0));
                cmb_KategoriFiltre.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kategoriler yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KitaplariYukle()
        {
            try
            {
                using var baglanti = new SqliteConnection(Veritabani.BaglantiCumlesi);
                baglanti.Open();
                const string sorgu = @"SELECT k.Id, k.KitapAdi AS 'Kitap Adı', k.YazarAdi AS 'Yazar',
                    COALESCE(k.Kategori, '') AS 'Kategori', k.ToplamSayfa AS 'Sayfa',
                    COALESCE(kk.KaldigiSayfa, 0) AS 'Kaldığım Sayfa',
                    COALESCE(kk.Durum, 'Okunacak') AS 'Durum'
                    FROM Kitaplar k
                    LEFT JOIN KullaniciKitap kk ON kk.KitapId = k.Id AND kk.KullaniciId = @uid
                    WHERE k.KitapAdi LIKE @ad AND k.YazarAdi LIKE @yazar
                    AND (@kategori = '' OR COALESCE(k.Kategori, '') = @kategori)
                    AND (@durum = '' OR COALESCE(kk.Durum, 'Okunacak') = @durum)
                    ORDER BY k.KitapAdi";

                using var komut = new SqliteCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@uid", AktifOturum.MevcutKullanici?.Id ?? 0);
                komut.Parameters.AddWithValue("@ad", "%" + txt_KitapAdiArama.Text.Trim() + "%");
                komut.Parameters.AddWithValue("@yazar", "%" + txt_YazarArama.Text.Trim() + "%");
                komut.Parameters.AddWithValue("@kategori", cmb_KategoriFiltre.SelectedIndex > 0 ? cmb_KategoriFiltre.Text : "");
                komut.Parameters.AddWithValue("@durum", cmb_DurumFiltre.SelectedIndex > 0 ? cmb_DurumFiltre.Text : "");

                var tablo = new DataTable();
                using (var okuyucu = komut.ExecuteReader()) tablo.Load(okuyucu);
                dgv_Kitaplar.DataSource = tablo;
                if (dgv_Kitaplar.Columns.Contains("Id")) dgv_Kitaplar.Columns["Id"].Visible = false;
                dgv_Kitaplar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgv_Kitaplar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgv_Kitaplar.MultiSelect = false;
                lbl_ToplamKitap.Text = $"Takipteki Kitap Sayısı: {tablo.Rows.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Okuma kayıtları yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FiltreDegisti(object sender, EventArgs e) => KitaplariYukle();

        private void btn_FiltreTemizle_Click(object sender, EventArgs e)
        {
            txt_KitapAdiArama.Clear();
            txt_YazarArama.Clear();
            if (cmb_KategoriFiltre.Items.Count > 0) cmb_KategoriFiltre.SelectedIndex = 0;
            if (cmb_DurumFiltre.Items.Count > 0) cmb_DurumFiltre.SelectedIndex = 0;
            KitaplariYukle();
        }

        private void btn_DetayGoster_Click(object sender, EventArgs e)
        {
            if (dgv_Kitaplar.CurrentRow == null || dgv_Kitaplar.CurrentRow.Cells["Id"].Value == null)
            {
                MessageBox.Show("Lütfen bir kitap seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int kitapId = Convert.ToInt32(dgv_Kitaplar.CurrentRow.Cells["Id"].Value);
            using var form = new frm_KitapDetay(kitapId);
            form.ShowDialog();
            KitaplariYukle();
        }
    }
}
