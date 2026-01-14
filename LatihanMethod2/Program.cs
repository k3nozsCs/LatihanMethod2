int jumlah;
decimal harga, diskon, totalbyr;

static decimal hitungdiskon(int jmlitm)
{
    if (jmlitm == 5) return 50000m;
    else if (jmlitm == 10) return 75000m;
    else return 0m;
}

static decimal hitungtotal(int jlmitm, decimal hrgitm , decimal dskitm)
{
    return (jlmitm * hrgitm) - dskitm;
}
Console.WriteLine("Masukkan Jumlah Item : ");
jumlah = int.Parse(Console.ReadLine());

Console.WriteLine("Masukkan Harga Per Item : ");
harga = decimal.Parse(Console.ReadLine());

diskon = hitungdiskon(jumlah);

totalbyr = hitungtotal(jumlah, harga, diskon);

Console.WriteLine($"Total yang Harus Dibayar : {totalbyr}");