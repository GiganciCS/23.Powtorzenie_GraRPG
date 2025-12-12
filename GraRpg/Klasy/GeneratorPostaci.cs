using System.Collections.Generic;
namespace generator;
using mag;
using wojownik;

public class GeneratorPostaci
{
    private Random GeneratorLiczb;
    private List<string> Imiona;
    public GeneratorPostaci()
    {
      GeneratorLiczb = new Random();
      Imiona = new List<string>();
      Imiona.Add("Max");
      Imiona.Add("Vladimir");
      Imiona.Add("Nieznajomy");
      Imiona.Add("Garard");
      Imiona.Add("John");
      Imiona.Add("Veigar");
    }

    public Wojownik GenerujWojownika()
    {
       int hp = GeneratorLiczb.Next(150,300);
       int atak = GeneratorLiczb.Next(5,15);
       string imie = Imiona[GeneratorLiczb.Next(0, Imiona.Count)];
       Imiona.Remove(imie);
       Wojownik woj = new Wojownik(hp, imie, atak, 5);

       return woj;
    }

    public Mag GenerujMaga()
    {
       int hp = GeneratorLiczb.Next(150,300);
       int atak = GeneratorLiczb.Next(5,15);
       string imie = Imiona[GeneratorLiczb.Next(0, Imiona.Count)];
       Imiona.Remove(imie);
       Mag mag = new Mag(hp, imie, atak, 10);

       return mag;
    }


}