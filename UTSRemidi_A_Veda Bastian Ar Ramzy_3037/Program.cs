using System;
using System.Collections.Generic;

namespace SistemMBG
{
    // 1. Class, Object, Attribute, dan Method
    public class Sekolah
    {
        public string IdSekolah { get; set; }
        public string NamaSekolah { get; set; } 
        public int JumlahPaketDiterima { get; set; }

        public Sekolah(string idSekolah, string namaSekolah, int jumlahPaketDiterima = 0)
        {
            IdSekolah = idSekolah;
            NamaSekolah = namaSekolah;
            JumlahPaketDiterima = jumlahPaketDiterima < 0 ? 0 : jumlahPaketDiterima;
        }

        public void TampilInfo()
        {
            Console.WriteLine($"[Sekolah] ID: {IdSekolah} | Nama: {NamaSekolah} | Paket Diterima: {JumlahPaketDiterima}");
        }
    }

    // 2. Encapsulation 
    public abstract class PaketMBG
    {

        private string idPaket;
        private string namaPaket;
        private int stokDapur;

        public string IdPaket
        {
            get { return idPaket; }
            set { idPaket = value; }
        }

        public string NamaPaket
        {
            get { return namaPaket; }
            set { namaPaket = value; }
        }

        public int StokDapur
        {
            get { return stokDapur; }
            private set { stokDapur = value < 0 ? 0 : value; }
        }

        protected PaketMBG(string idPaket, string namaPaket, int stokDapur)
        {
            this.idPaket = idPaket;
            this.namaPaket = namaPaket;
            this.stokDapur = stokDapur < 0 ? 0 : stokDapur;
        }

        public bool KurangiStok(int jumlah)
        {
            if (jumlah <= 0)
            {
                Console.WriteLine("Gagal mengurangi stok: jumlah pengurangan harus lebih dari 0.");
                return false;
            }

            if (jumlah > stokDapur)
            {
                Console.WriteLine($"Gagal mengurangi stok: jumlah ({jumlah}) melebihi stok dapur ({stokDapur}).");
                return false;
            }

            stokDapur -= jumlah;
            return true;
        }

        // 5. Abstract method wajib diimplementasikan class turunan
        public abstract int HitungBiaya(int jumlah);

        public virtual void TampilInfoPaket()
        {
            Console.WriteLine($"[Paket] ID: {IdPaket} | Nama: {NamaPaket} | Stok Dapur: {StokDapur}");
        }
    }

    // 3. Inheritance & 4. Polymorphism 
    public class PaketReguler : PaketMBG
    {
        public const int HargaPerPaket = 15000;
        public string Komposisi { get; } = "Nasi, Ayam, Sayur, Buah";

        public PaketReguler(string idPaket, string namaPaket, int stokDapur)
            : base(idPaket, namaPaket, stokDapur)
        {
        }

        // 4. Override HitungBiaya untuk PaketReguler
        public override int HitungBiaya(int jumlah)
        {
            return jumlah * HargaPerPaket;
        }

        public override void TampilInfoPaket()
        {
            Console.WriteLine($"[Reguler] ID: {IdPaket} | Nama: {NamaPaket} | Harga: Rp{HargaPerPaket:N0} | Stok: {StokDapur} | Menu: {Komposisi}");
        }
    }

    // 3. Inheritance & 4. Polymorphism 
    public class PaketKhusus : PaketMBG
    {
        public const int HargaPerPaket = 20000;
        public string JenisDiet { get; set; }

        public PaketKhusus(string idPaket, string namaPaket, int stokDapur, string jenisDiet)
            : base(idPaket, namaPaket, stokDapur)
        {
            JenisDiet = jenisDiet;
        }

        // 4. Override HitungBiaya untuk PaketKhusus
        public override int HitungBiaya(int jumlah)
        {
            return jumlah * HargaPerPaket;
        }

        public override void TampilInfoPaket()
        {
            Console.WriteLine($"[Khusus - {JenisDiet}] ID: {IdPaket} | Nama: {NamaPaket} | Harga: Rp{HargaPerPaket:N0} | Stok: {StokDapur}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("====== NOMOR 1: CLASS, OBJECT, ATTRIBUTE, DAN METHOD ======");
            Sekolah sekolah1 = new Sekolah("SCH-01", "SDN 1 Sukorejo", 50);
            Sekolah sekolah2 = new Sekolah("SCH-02", "SMPN 3 Jember", 30);
            sekolah1.TampilInfo();
            sekolah2.TampilInfo();

            Console.WriteLine("====== NOMOR 2: ENCAPSULATION ======");
            PaketReguler cekEncapReguler = new PaketReguler("PKT-REG-ENC", "Paket Reguler Uji Stok", 50);
            cekEncapReguler.KurangiStok(15);
            cekEncapReguler.KurangiStok(100);
            cekEncapReguler.KurangiStok(-2);
            Console.WriteLine($"Stok tersisa setelah uji encapsulation: {cekEncapReguler.StokDapur}");

            Console.WriteLine("====== NOMOR 3: INHERITANCE ======");
            PaketReguler paketReguler = new PaketReguler("PKT-REG", "Paket Sehat Reguler", 120);
            PaketKhusus paketKhusus = new PaketKhusus("PKT-KHS", "Paket Diet Khusus", 40, "Bebas Gluten");
            paketReguler.TampilInfoPaket();
            paketKhusus.TampilInfoPaket();

            Console.WriteLine("====== NOMOR 4: POLYMORPHISM ======");
            PaketMBG poliReguler = paketReguler;
            PaketMBG poliKhusus = paketKhusus;
            Console.WriteLine($"Biaya 25 {poliReguler.NamaPaket}: Rp{poliReguler.HitungBiaya(25):N0}");
            Console.WriteLine($"Biaya 10 {poliKhusus.NamaPaket}: Rp{poliKhusus.HitungBiaya(10):N0}");

            Console.WriteLine("====== NOMOR 5: ABSTRACT CLASS ======");
            Console.WriteLine("PaketMBG adalah abstract class sehingga tidak dapat diinstansiasi langsung, dan HitungBiaya diwajibkan di-override oleh class turunan.");

        }
    }
}
