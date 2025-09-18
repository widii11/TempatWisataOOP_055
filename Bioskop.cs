using System;

class Film
{
    // Encapsulation: atribut private
    private string judul;
    private string genre;
    private int durasi; // dalam menit

    // Constructor
    public Film(string judul, string genre, int durasi)
    {
        this.judul = judul;
        this.genre = genre;
        this.durasi = durasi;
    }

    // Getter & Setter
    public string Judul
    {
        get { return judul; }
        set { judul = value; }
    }

    public string Genre
    {
        get { return genre; }
        set { genre = value; }
    }

    public int Durasi
    {
        get { return durasi; }
        set 
        { 
            if (value > 0) durasi = value; 
            else Console.WriteLine("Durasi harus lebih dari 0 menit!");
        }
    }

    // Method untuk menampilkan info film
    public void TampilkanInfo()
    {
        Console.WriteLine($"Judul : {judul}");
        Console.WriteLine($"Genre : {genre}");
        Console.WriteLine($"Durasi: {durasi} menit\n");
    }
}

class Bioskop
{
    private string namaBioskop;
    private Film film; // composition sederhana: bioskop punya film

    // Constructor
    public Bioskop(string namaBioskop, Film film)
    {
        this.namaBioskop = namaBioskop;
        this.film = film;
    }

    // Method menampilkan film yang tayang
    public void TampilkanJadwal()
    {
        Console.WriteLine($"=== {namaBioskop} ===");
        Console.WriteLine("Film yang sedang tayang di Bioskop");
        film.TampilkanInfo();
    }
}

class Program
{
    static void Main()
    {
        // Membuat object Film
        Film film1 = new Film("Avengers: Endgame", "Action", 180);

        // Membuat object Bioskop
        Bioskop bioskop1 = new Bioskop("XXI SUPER AMAZING", film1);

        // Menampilkan jadwal film
        bioskop1.TampilkanJadwal();
    }
}
