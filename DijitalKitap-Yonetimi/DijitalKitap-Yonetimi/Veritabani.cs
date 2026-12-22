using Microsoft.Data.Sqlite;
using System;
using System.IO;

namespace DijitalKitap_Yonetimi
{
    public static class Veritabani
    {
        // Veritabanı dosyası doğrudan projenin çalıştığı klasörde oluşur (exe yanında)
        private static readonly string dbYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "kitaplar.db");
        public static readonly string BaglantiCumlesi = $"Data Source={dbYolu}";

        public static void VeritabaniHazirla()
        {
            using (var baglanti = new SqliteConnection(BaglantiCumlesi))
            {
                baglanti.Open();

                string tabloSorgulari = @"
                    CREATE TABLE IF NOT EXISTS Kullanicilar (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        AdSoyad TEXT NOT NULL,
                        KullaniciAdi TEXT NOT NULL UNIQUE,
                        Sifre TEXT NOT NULL,
                        Rol TEXT NOT NULL -- 'Admin' veya 'Okuyucu'
                    );

                    CREATE TABLE IF NOT EXISTS Kitaplar (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        KitapAdi TEXT NOT NULL,
                        YazarAdi TEXT NOT NULL,
                        Kategori TEXT,
                        ToplamSayfa INTEGER NOT NULL,
                        Yayinevi TEXT,
                        KapakResmiYolu TEXT
                    );

                    CREATE TABLE IF NOT EXISTS KullaniciKitap (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        KullaniciId INTEGER NOT NULL,
                        KitapId INTEGER NOT NULL,
                        KaldigiSayfa INTEGER DEFAULT 0,
                        Durum TEXT DEFAULT 'Okunacak', -- 'Okunacak', 'Okunuyor', 'Tamamlandı'
                        Notlar TEXT,
                        FOREIGN KEY (KullaniciId) REFERENCES Kullanicilar(Id),
                        FOREIGN KEY (KitapId) REFERENCES Kitaplar(Id)
                    );

                    -- Test için varsayılan Admin ve Okuyucu hesabı (yoksa ekler)
                    INSERT OR IGNORE INTO Kullanicilar (Id, AdSoyad, KullaniciAdi, Sifre, Rol)
                    VALUES 
                    (1, 'Müslüm Sezgin', 'admin', '1234', 'Admin'),
                    (2, 'Test Okuyucu', 'okuyucu', '1234', 'Okuyucu');
                ";

                using (var komut = new SqliteCommand(tabloSorgulari, baglanti))
                {
                    komut.ExecuteNonQuery();
                }

                OrnekKitaplariEkle(baglanti);
            }
        }

        private static void OrnekKitaplariEkle(SqliteConnection baglanti)
        {
            string[,] kitaplar =
            {
                { "Kürk Mantolu Madonna", "Sabahattin Ali", "Roman", "160", "Yapı Kredi Yayınları" },
                { "İnce Memed", "Yaşar Kemal", "Roman", "436", "Yapı Kredi Yayınları" },
                { "Saatleri Ayarlama Enstitüsü", "Ahmet Hamdi Tanpınar", "Roman", "382", "Dergah Yayınları" },
                { "Tutunamayanlar", "Oğuz Atay", "Roman", "724", "İletişim Yayınları" },
                { "Sefiller", "Victor Hugo", "Roman", "1728", "İş Bankası Kültür Yayınları" },
                { "Suç ve Ceza", "Fyodor Dostoyevski", "Roman", "687", "İş Bankası Kültür Yayınları" },
                { "Simyacı", "Paulo Coelho", "Roman", "184", "Can Yayınları" },
                { "1984", "George Orwell", "Bilim Kurgu", "352", "Can Yayınları" },
                { "Dönüşüm", "Franz Kafka", "Klasik", "104", "İş Bankası Kültür Yayınları" },
                { "Beyaz Zambaklar Ülkesinde", "Grigory Petrov", "Kişisel Gelişim", "144", "Kaknüs Yayınları" },
                { "Küçük Prens", "Antoine de Saint-Exupéry", "Çocuk", "96", "Can Çocuk Yayınları" },
                { "Şeker Portakalı", "Jose Mauro de Vasconcelos", "Roman", "200", "Can Yayınları" },
                { "Bir Bilim Adamının Romanı", "Oğuz Atay", "Biyografi", "280", "İletişim Yayınları" },
                { "Nutuk", "Mustafa Kemal Atatürk", "Tarih", "608", "Türkiye İş Bankası Kültür Yayınları" },
                { "Devlet", "Platon", "Felsefe", "264", "İş Bankası Kültür Yayınları" },
                { "Fahrenheit 451", "Ray Bradbury", "Bilim Kurgu", "208", "İthaki Yayınları" },
                { "Hayvan Çiftliği", "George Orwell", "Siyasi Roman", "152", "Can Yayınları" },
                { "Martı", "Richard Bach", "Kişisel Gelişim", "80", "Martı Yayınları" },
                { "İnsan Ne İle Yaşar?", "Lev Tolstoy", "Klasik", "128", "İş Bankası Kültür Yayınları" },
                { "Kayıp Zamanın İzinde", "Marcel Proust", "Klasik", "320", "Yapı Kredi Yayınları" }
            };

            const string sorgu = @"
                INSERT INTO Kitaplar (KitapAdi, YazarAdi, Kategori, ToplamSayfa, Yayinevi)
                SELECT @ad, @yazar, @kategori, @sayfa, @yayinevi
                WHERE NOT EXISTS (SELECT 1 FROM Kitaplar WHERE KitapAdi = @ad AND YazarAdi = @yazar);";

            using var komut = new SqliteCommand(sorgu, baglanti);
            for (int i = 0; i < kitaplar.GetLength(0); i++)
            {
                komut.Parameters.Clear();
                komut.Parameters.AddWithValue("@ad", kitaplar[i, 0]);
                komut.Parameters.AddWithValue("@yazar", kitaplar[i, 1]);
                komut.Parameters.AddWithValue("@kategori", kitaplar[i, 2]);
                komut.Parameters.AddWithValue("@sayfa", int.Parse(kitaplar[i, 3]));
                komut.Parameters.AddWithValue("@yayinevi", kitaplar[i, 4]);
                komut.ExecuteNonQuery();
            }
        }
    }
}