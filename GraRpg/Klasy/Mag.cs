using hero;
namespace mag;

public class Mag : Hero
{
    private int Moc;

    public Mag (int hp, string nazwa, int atak, int moc) : base(hp,nazwa,atak)
    {
        this.Moc = moc;
    }

    public override void OdejmijHp(int ileHp)
    {
        this.Hp -= ileHp;
    }

    public override int PobierzSileAtaku()
    {
        return (this.Atak + (Moc / 5));
    }

}