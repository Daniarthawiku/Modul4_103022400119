using System;
using System.Collections.Generic;

public class KodePaket
{
    public string getKodePaket(string namaPaket)
    {
        Dictionary<string, string> tabelKodePaket = new Dictionary<string, string>()
        {
            { "Basic", "P201" },
            { "Standard", "P202" },
            { "Premium", "P203" },
            { "Unlimited", "P204" },
            { "Gaming", "P205" },
            { "Streaming", "P206" },
            { "Family", "P207" },
            { "Business", "P208" },
            { "Student", "P209" },
            { "Traveler", "P210" },
        };
        return tabelKodePaket[namaPaket];
    }

    public static void Main(string[] args)
    {
        KodePaket kodePaket = new KodePaket();
        Console.WriteLine("Masukkan nama paket: ");
        string namaPaket = Console.ReadLine();
        
            string kode = kodePaket.getKodePaket(namaPaket);
            Console.WriteLine($"Kode paket untuk {namaPaket} adalah: {kode}");
    }
}