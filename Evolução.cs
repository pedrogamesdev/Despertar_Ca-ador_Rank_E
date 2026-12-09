using System;
using System.IO;

class Evoluir
{
    private int XPAtual;
    private int XPNecessario;
    private int IncrementoXP;
    private string caminhoFicheiro;

    public Evoluir()
    {
        XPAtual = 0;
        XPNecessario = 25;
        IncrementoXP = 10;
        caminhoFicheiro = "registo_cacador.txt";
    }

    public int ObterXPAtual() { return XPAtual; }
    public int ObterXPNecessario() { return XPNecessario; }

    public void GanharXP(int xpRecebido, Principal heroi)
    {
        if (xpRecebido <= 0)
        {
            return;
        }

        XPAtual += xpRecebido;
        Console.WriteLine($"Você ganhou {xpRecebido} de XP! ({XPAtual}/{XPNecessario})");

        while (XPAtual >= XPNecessario)
        {
            XPAtual -= XPNecessario;
            XPNecessario += IncrementoXP;

            int bonusHP = 25;
            int bonusMana = 10;
            int bonusAtaque = 4;
            int bonusDefesa = 3;

            if (heroi.ObterNivel() >= 6)
            {
                bonusAtaque += 1;
                bonusDefesa += 1;
            }

            heroi.AplicarEvolucao(bonusHP, bonusMana, bonusAtaque, bonusDefesa);

            Console.WriteLine($"\n[Sistema: Você subiu para o Nível {heroi.ObterNivel()}!]");
            Console.WriteLine($"HP: {heroi.ObterHPParcial()}/{heroi.ObterHPTotal()} | Mana: {heroi.ObterMana()}/{heroi.ObterManaTotal()}");
            Console.WriteLine($"Ataque: {heroi.ObterAtaque()} | Defesa: {heroi.ObterDefesa()}");
            Console.WriteLine($"Próximo nível em: {XPNecessario} XP\n");

            RegistarEvento($"[{DateTime.Now:yyyy-MM-dd HH:mm}] {heroi.ObterNome()} subiu para o Nível {heroi.ObterNivel()} (HP: {heroi.ObterHPTotal()}, Atk: {heroi.ObterAtaque()}, Def: {heroi.ObterDefesa()}).");
        }
    }

    public void RegistarEvento(string linha)
    {
        File.AppendAllText(caminhoFicheiro, linha + Environment.NewLine);
    }

    public void MostrarRegisto()
    {
        if (!File.Exists(caminhoFicheiro))
        {
            Console.WriteLine("\nAinda não existe nenhum registo guardado.");
            return;
        }

        Console.WriteLine("\n╔════════════════════════════════════════════════════════╗");
        Console.WriteLine("║               REGISTO DO CAÇADOR (FICHEIRO)            ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════╝");
        string conteudo = File.ReadAllText(caminhoFicheiro);
        Console.WriteLine(conteudo);
    }
}
