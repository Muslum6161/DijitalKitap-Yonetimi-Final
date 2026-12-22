using Microsoft.Data.Sqlite;
using System;
using System.Data;
using System.Windows.Forms;

namespace DijitalKitap_Yonetimi
{
    public partial class frm_Kutuphane : Form
    {
        public frm_Kutuphane()
        {
            InitializeComponent();
            Load += frm_Kutuphane_Load;
            txt_KitapAdiArama.TextChanged += FiltreDegisti;
            txt_YazarArama.TextChanged += FiltreDegisti;
            cmb_KategoriFiltre.SelectedIndexChanged += FiltreDegisti;
            cmb_DurumFiltre.SelectedIndexChanged += FiltreDegisti;
            btn_FiltreTemizle.Click += btn_FiltreTemizle_Click;
            btn_Duzenle.Click += btn_Duzenle_Click;
            btn_Sil.Click += btn_Sil_Click;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btn_DetayGoster_Click(object sender, EventArgs e)
        {
            int? kitapId = SeciliKitapId();
            if (kitapId.HasValue) new frm_KitapDetay(kitapId.Value).ShowDialog();
        }

        private void frm_Kutuphane_Load(object sender, EventArgs e)
        {
            cmb_DurumFiltre.Items.AddRange(new object[] { "Tümü", "Okunacak", "Okunuyor", "Tamamlandı" });
            cmb_DurumFiltre.SelectedIndex = 0;
            KategorileriYukle();
            KitaplariYukle();
            YetkileriUygula();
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
                string sorgu = @"SELECT k.Id, k.KitapAdi AS 'Kitap Adı', k.YazarAdi AS 'Yazar',
                    COALESCE(k.Kategori, '') AS 'Kategori', k.ToplamSayfa AS 'Sayfa',
                    COALESCE(kk.Durum, 'Okunacak') AS 'Durum'
                    FROM Kitaplar k LEFT JOIN KullaniciKitap kk ON kk.KitapId = k.Id AND kk.KullaniciId = @uid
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
                using (var okuyucu = komut.ExecuteReader())
                {
                    tablo.Load(okuyucu);
                }
                dgv_Kitaplar.DataSource = tablo;
                if (dgv_Kitaplar.Columns.Contains("Id")) dgv_Kitaplar.Columns["Id"].Visible = false;
                dgv_Kitaplar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgv_Kitaplar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgv_Kitaplar.MultiSelect = false;
                lbl_ToplamKitap.Text = $"Toplam Kitap Sayısı: {tablo.Rows.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kitaplar yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void YetkileriUygula()
        {
            bool admin = AktifOturum.AdminMi();
            btn_Duzenle.Visible = admin;
            btn_Sil.Visible = admin;
        }

        private int? SeciliKitapId()
        {
            if (dgv_Kitaplar.CurrentRow == null || dgv_Kitaplar.CurrentRow.Cells["Id"].Value == null) return null;
            return Convert.ToInt32(dgv_Kitaplar.CurrentRow.Cells["Id"].Value);
        }

        private void btn_Duzenle_Click(object sender, EventArgs e)
        {
            if (!AktifOturum.AdminMi()) return;
            int? kitapId = SeciliKitapId();
            if (!kitapId.HasValue)
            {
                MessageBox.Show("Lütfen düzenlemek için bir kitap seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var form = new frm_KitapEkleDuzenle(kitapId.Value);
            if (form.ShowDialog() == DialogResult.OK)
            {
                KategorileriYukle();
                KitaplariYukle();
            }
        }

        private void btn_Sil_Click(object sender, EventArgs e)
        {
            if (!AktifOturum.AdminMi()) return;
            int? kitapId = SeciliKitapId();
            if (!kitapId.HasValue)
            {
                MessageBox.Show("Lütfen silmek için bir kitap seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string kitapAdi = Convert.ToString(dgv_Kitaplar.CurrentRow.Cells["Kitap Adı"].Value);
            if (MessageBox.Show($"'{kitapAdi}' kitabı silinsin mi?", "Silme onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                using var baglanti = new SqliteConnection(Veritabani.BaglantiCumlesi);
                baglanti.Open();
                using var transaction = baglanti.BeginTransaction();
                using (var detayKomut = new SqliteCommand("DELETE FROM KullaniciKitap WHERE KitapId = @id", baglanti, transaction))
                {
                    detayKomut.Parameters.AddWithValue("@id", kitapId.Value);
                    detayKomut.ExecuteNonQuery();
                }
                using (var kitapKomut = new SqliteCommand("DELETE FROM Kitaplar WHERE Id = @id", baglanti, transaction))
                {
                    kitapKomut.Parameters.AddWithValue("@id", kitapId.Value);
                    kitapKomut.ExecuteNonQuery();
                }
                transaction.Commit();
                KategorileriYukle();
                KitaplariYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kitap silinemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
