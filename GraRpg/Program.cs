using System.Threading;
namespace GraRpg;
using generator;
using wojownik;
using mag;

class Program
{
    static void Main(string[] args)
    {
        int delay = 3000;
        GeneratorPostaci kreator = new GeneratorPostaci();

        Wojownik zolnierz = kreator.GenerujWojownika();
        Mag czarodziej = kreator.GenerujMaga();

        Console.WriteLine("Witaj w grze Ostateczne Starcie Klas!");
        Thread.Sleep(delay);
        Console.Clear();
        Console.WriteLine("Na twej drodze pojawił się przeciwnik!");
        Thread.Sleep(delay);
        czarodziej.WyswietlStatystyki();
        Thread.Sleep(delay);
        Console.WriteLine("Atakujesz go czy uciekasz? (atak/ucieczka)");

        string decyzja = Console.ReadLine() ?? "ucieczka";


        if(decyzja != "atak")
        {
            Console.Clear();
            Console.WriteLine("Porzucasz pole bitwy...");
            Thread.Sleep(delay);
            return;
        }

        Console.WriteLine("Do ataku!");

        while(zolnierz.Hp >= 0 && czarodziej.Hp >= 0)
        {
            Console.WriteLine($"Gracz {czarodziej.Nazwa} atakuje!");
            int atakP = czarodziej.PobierzSileAtaku();
            zolnierz.OdejmijHp(atakP);
            Console.WriteLine($"Pozostało ci {zolnierz.Hp} życia");
            
            if (zolnierz.Hp <= 0) break;

            Thread.Sleep(1000);

            Console.WriteLine($"Gracz {zolnierz.Nazwa} atakuje!");
            int atakG = zolnierz.PobierzSileAtaku();
            czarodziej.OdejmijHp(atakG);
            Console.WriteLine($"Preciwnikowi pozostało {czarodziej.Hp} życia");

            if (czarodziej.Hp <= 0) break;

            Thread.Sleep(1000);

        }

        if (zolnierz.Hp <= 0) Console.WriteLine($"Zostałeś pokonany! Przeciwnik {czarodziej.Nazwa} wygrał");
        else Console.WriteLine($"Gratulacje, pokonałeś {czarodziej.Nazwa}!");

    }
}
