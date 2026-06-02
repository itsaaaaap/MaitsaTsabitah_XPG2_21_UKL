
using System.Collections;

List <Stand> daftarStand = new List<Stand>()
{
    new StandOutdoor("Outdoor1", 400000, true, 75000),
    new StandOutdoor("Outdoor2", 500000, true, 75000),
    new StandIndoor("Indoor1", 700000, true),
    new StandIndoor("Indoor2", 800000, true),
    new StandPremium("Premium1", 1800000, true),
    new StandPremium("Premium2", 2000000, true),
};

while (true)
{
    

    Console.WriteLine("======= Moklet Expo Management Centre =======");
    Console.WriteLine("Daftar Stand:");
    foreach (var stand in daftarStand)
    {
        stand.DisplayInfo();
    }

    Console.WriteLine("Pilihan Menu: ");
    Console.WriteLine("1. Sewa Stand\n2. Akhiri Sewa Stand\n3. Keluar");
    Console.Write("\nPilih Menu : ");
    string pilihan = Console.ReadLine();

    if (pilihan == "1")
    {
        Console.Write("Nama Stand yang ingin di sewa : ");
        string nama_stand = Console.ReadLine();

        var cari_stand = daftarStand.FirstOrDefault(s => string.Equals(nama_stand, s.NamaStand, StringComparison.OrdinalIgnoreCase));
        if (cari_stand == null)
        {
            Console.WriteLine($"Stand dengan nama stand {nama_stand} tidak ditemukan.");
        }
        else if (cari_stand.IsAvailable1)
        {
            Console.WriteLine($"Stand ditemukan: {cari_stand.NamaStand} | Rp {cari_stand.HargaSewaPerHari} / hari");

            Console.Write("Masukkan jumlah hari: ");
            int hari = int.Parse(Console.ReadLine());

            double total_sewa = cari_stand.HitungTotal(hari);

            Console.WriteLine($"\nTotal biaya: Rp {total_sewa}");

            cari_stand.UbahStatus();

            Console.WriteLine($"\nStand {cari_stand.NamaStand} berhasil disewakan selama {hari} hari.");
        }
        else
        {
            Console.WriteLine($"Maaf, {nama_stand} sudah tidak tersedia untuk disewa.");
        }
    }

    else if (pilihan == "2")
    {
        Console.Write("Masukkan nama stand :\n");
        string namaStand = Console.ReadLine();

        var cari_stand = daftarStand.FirstOrDefault(s => string.Equals(namaStand, s.NamaStand, StringComparison.OrdinalIgnoreCase));

        if (cari_stand == null)
        {
            Console.WriteLine($"Stand dengan nama {namaStand} tidak ditemukan.");
        }
        else if (cari_stand.IsAvailable1)
        {
            Console.WriteLine("Stand belum disewa.");
        }
        else
        {
            cari_stand.UbahStatus();
            Console.WriteLine($"Sewa stand {cari_stand.NamaStand} berhasil diakhiri.");
        }

    }
    else if (pilihan == "3")
    {
        Console.WriteLine("Tekan ENTER untuk menutup aplikasi . . .");
        Console.ReadLine();
        break;
    }
    else
    {
        Console.WriteLine("\nPilihan Tidak valid/invalid.");
    }

   
}
class Stand
{
    protected string namaStand;
    protected double _HargaSewaPerHari;
    protected bool IsAvailable;


    public Stand( string namaStand, double hargaSewaPerHari, bool IsAvailable)
    {
        this.namaStand = namaStand;
        this._HargaSewaPerHari = hargaSewaPerHari;
        this.IsAvailable = IsAvailable;

    }

    public string NamaStand
    {
        get { return namaStand; }
        set { namaStand = value; }
    }

    public double HargaSewaPerHari
    {
        get { return _HargaSewaPerHari; }
        set
        {
            if (value < 0)
            {
                Console.WriteLine("Harga sewa tidak boleh negatif.");
            }
            else
            {
                _HargaSewaPerHari = value;
            }
        }
    }
    public bool IsAvailable1
    {
        get { return IsAvailable; }
    }


    public void DisplayInfo()
    {
        String status = IsAvailable ? "Tersedia" : "Tidak Tersedia";
        Console.WriteLine($" {NamaStand}     | Rp. {HargaSewaPerHari} / hari | {status} ");
    }


    public void UbahStatus()
    {
        IsAvailable = !IsAvailable;
    }


    public virtual double HitungTotal(int jumlahHari)
    {
        return _HargaSewaPerHari * jumlahHari;
    }


}
class StandOutdoor : Stand
{
   protected double _BiayaTenda = 75000;
    public StandOutdoor(string namaStand, double hargaSewaPerHari, bool IsAvailable, double biayaTenda)
        : base(namaStand, hargaSewaPerHari, IsAvailable)
    {
        this._BiayaTenda = biayaTenda;
    }
    public double BiayaTenda
    {
        get { return _BiayaTenda; }
        set
        {
            if (value < 0)
            {
                Console.WriteLine("Biaya tenda tidak boleh negatif.");
            }
            else
            {
                _BiayaTenda = value;
            }
        }
    }
    public override double HitungTotal(int jumlahHari)
    {
        return (HargaSewaPerHari * jumlahHari) +
               (BiayaTenda * jumlahHari);
    }
}

class StandIndoor : Stand
{
    protected double _BiayaListrik = 100000;
    public StandIndoor(string namaStand, double hargaSewaPerHari, bool IsAvailable)
        : base(namaStand, hargaSewaPerHari, IsAvailable)
    {
       
    }
    public double BiayaListrik
    {
        get { return _BiayaListrik; }
    }

    public override double HitungTotal(int jumlahHari)
    {
        return (HargaSewaPerHari * jumlahHari) +
               (BiayaListrik * jumlahHari);
    }   
}
class StandPremium : Stand
{
    protected double _biayaKeamanan = 300000;

    public StandPremium(string namaStand, double hargaSewaPerHari, bool IsAvailable)
        : base(namaStand, hargaSewaPerHari, IsAvailable)
    {

    }
    public double BiayaKeamanan
    {
        get { return _biayaKeamanan; }
    }

    public override double HitungTotal(int jumlahHari)
    {
        return (HargaSewaPerHari * jumlahHari) + (BiayaKeamanan);
    }
}