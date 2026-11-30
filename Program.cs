using System.Text;

Console.OutputEncoding = Encoding.UTF8;

string[] adlar = { "Taş", "Kağıt", "Makas" };
int oyuncuSkor = 0, botSkor = 0, berabere = 0;

Console.WriteLine("=== Taş Kağıt Makas ===");

while (true)
{
    Console.Write("\n1) Taş  2) Kağıt  3) Makas  0) Çıkış\nSeçimin: ");
    string? giris = Console.ReadLine()?.Trim();

    if (giris is null or "0") break;

    if (!int.TryParse(giris, out int secim) || secim < 1 || secim > 3)
    {
        Console.WriteLine("Lütfen 0, 1, 2 veya 3 yaz.");
        continue;
    }

    int oyuncu = secim - 1;
    int bot = Random.Shared.Next(3); // Bot seçimini rastgele yapar

    Console.WriteLine($"Sen: {adlar[oyuncu]}  |  Bot: {adlar[bot]}");

    // 0 = berabere, 1 = oyuncu kazanır, 2 = bot kazanır
    int sonuc = (oyuncu - bot + 3) % 3;

    if (sonuc == 0)
    {
        berabere++;
        Yaz("Berabere!", ConsoleColor.Yellow);
    }
    else if (sonuc == 1)
    {
        oyuncuSkor++;
        Yaz("Kazandın!", ConsoleColor.Green);
    }
    else
    {
        botSkor++;
        Yaz("Bot kazandı!", ConsoleColor.Red);
    }

    Console.WriteLine($"Skor -> Sen: {oyuncuSkor}  Bot: {botSkor}  Berabere: {berabere}");
}

Console.WriteLine($"\nOyun bitti. Son skor -> Sen: {oyuncuSkor}  Bot: {botSkor}  Berabere: {berabere}");

static void Yaz(string mesaj, ConsoleColor renk)
{
    Console.ForegroundColor = renk;
    Console.WriteLine(mesaj);
    Console.ResetColor();
}
