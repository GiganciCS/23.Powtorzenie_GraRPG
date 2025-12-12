namespace hero;

public class Hero
{
    public int Hp;
    public string Nazwa;
    public int Atak;

    public Hero(int hp, string nazwa, int atak)
    {
        this.Hp = hp;
        this.Nazwa = nazwa;
        this.Atak = atak;
    }

    public void WyswietlStatystyki()
    {
        Console.WriteLine($"Postać {Nazwa} posiada {Hp} życia i {Atak} ataku");
    }

    public virtual void OdejmijHp(int ileHp)
    {
        this.Hp -= ileHp;
    }

    public virtual int PobierzSileAtaku()
    {
        return this.Atak;
    }
};