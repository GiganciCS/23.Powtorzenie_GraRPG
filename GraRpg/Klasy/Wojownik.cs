using hero;
namespace wojownik;

public class Wojownik : Hero
{
    private int Obrona;

    public Wojownik(int hp, string nazwa, int atak, int obrona) : base(hp,nazwa,atak)
    {
        this.Obrona = obrona;
    }

    public override void OdejmijHp(int ileHp)
    {
        this.Hp -= ileHp - (this.Obrona / 3);
    }

};