using System;

public class Monstro
{
    private string Nome;
    private int HPtotal;
    private int HPparcial;
    private int Mana;
    private int Ataque;
    private int Defesa;
    private int XP;

    public Monstro(string nome, int hpTotal, int mana, int ataque, int defesa, int xp)
    {
        Nome = nome;
        HPtotal = hpTotal;
        HPparcial = hpTotal;
        Mana = mana;
        Ataque = ataque;
        Defesa = defesa;
        XP = xp;
    }

    // Monstros básicos
    public static Monstro CriarSlime() { return new Monstro("Slime", 12, 0, 3, 0, 15); }
    public static Monstro CriarRato() { return new Monstro("Rato", 16, 0, 4, 1, 15); }
    public static Monstro CriarGoblin() { return new Monstro("Goblin", 35, 0, 15, 3, 25); }
    public static Monstro CriarLobo() { return new Monstro("Lobo", 42, 0, 18, 4, 30); }

    // Monstros Avançados
    public static Monstro CriarOrc() { return new Monstro("Orc", 55, 20, 26, 5, 50); }
    public static Monstro CriarLich() { return new Monstro("Lich Ancestral", 150, 60, 26, 10, 110); }
    public static Monstro CriarDragão() { return new Monstro("Dragão de Brasas", 250, 60, 60, 16, 150); }
    public static Monstro CriarCavaleiro() { return new Monstro("Cavaleiro Caído", 500, 100, 100, 24, 500); }

    public string ObterNome() { return Nome; }
    public int ObterHPParcial() { return HPparcial; }
    public int ObterHPTotal() { return HPtotal; }
    public int ObterAtaque() { return Ataque; }
    public int ObterDefesa() { return Defesa; }
    public int ObterXP() { return XP; }

    public void ReceberDano(int danoBruto)
    {
        int danoFinal = danoBruto - Defesa;
        if (danoFinal < 0)
        {
            danoFinal = 0;
        }

        HPparcial -= danoFinal;
        if (HPparcial < 0)
        {
            HPparcial = 0;
        }
    }

    public bool EstaVivo() { return HPparcial > 0; }

    public int Atacar()
    {
        if (Mana >= 20)
        {
            Mana -= 20;
            return Ataque + 5;
        }
        return Ataque;
    }
}