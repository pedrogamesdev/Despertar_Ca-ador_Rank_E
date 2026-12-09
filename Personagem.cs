using System;

class Principal
{
    private string Heroi;
    private int HPtotal;
    private int HPparcial;
    private int ManaTotal;
    private int ManaParcial;
    private int Ataque;
    private int Defesa;
    private int Nivel;

    public Principal(string heroi, int hpTotal, int manaTotal, int ataque, int defesa, int nivel)
    {
        Heroi = heroi.Trim();
        HPtotal = hpTotal;
        HPparcial = hpTotal;
        ManaTotal = manaTotal;
        ManaParcial = manaTotal;
        Ataque = ataque;
        Defesa = defesa;
        Nivel = nivel;
    }

    public string ObterNome() { return Heroi; }
    public int ObterHPParcial() { return HPparcial; }
    public int ObterHPTotal() { return HPtotal; }
    public int ObterMana() { return ManaParcial; }
    public int ObterManaTotal() { return ManaTotal; }
    public int ObterAtaque() { return Ataque; }
    public int ObterDefesa() { return Defesa; }
    public int ObterNivel() { return Nivel; }

    public bool EstaVivo() { return HPparcial > 0; }

    public int Atacar() { return Ataque; }

    public int AtaqueEspecial()
    {
        int custoMana = 10;
        if (ManaParcial >= custoMana)
        {
            ManaParcial -= custoMana;
            return Ataque * 2;
        }
        return -1;
    }

    public void Descansar()
    {
        int curaHP = HPtotal / 2;
        int curaMana = ManaTotal / 2;

        HPparcial += curaHP;
        if (HPparcial > HPtotal)
        {
            HPparcial = HPtotal;
        }

        ManaParcial += curaMana;
        if (ManaParcial > ManaTotal)
        {
            ManaParcial = ManaTotal;
        }
    }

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

    public void AplicarEvolucao(int bonusHP, int bonusMana, int bonusAtaque, int bonusDefesa)
    {
        Nivel += 1;
        HPtotal += bonusHP;
        HPparcial = HPtotal;
        ManaTotal += bonusMana;
        ManaParcial = ManaTotal;
        Ataque += bonusAtaque;
        Defesa += bonusDefesa;
    }
}