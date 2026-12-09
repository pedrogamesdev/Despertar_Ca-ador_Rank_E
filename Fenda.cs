using System;
using System.Threading;

class Fenda
{
    private int AndarAtual;
    private int VitoriasNoAndar;
    private Random Sorteio;
    private Monstro[,] MapaFenda;

    public Fenda()
    {
        AndarAtual = 1;
        VitoriasNoAndar = 0;
        Sorteio = new Random();
        MapaFenda = new Monstro[4, 5];
        PreencherMapaFenda();
    }

    private void PreencherMapaFenda()
    {
        for (int andar = 0; andar < 4; andar++)
        {
            for (int sala = 0; sala < 5; sala++)
            {
                if (sala == 4)
                {
                    MapaFenda[andar, sala] = andar switch
                    {
                        0 => Monstro.CriarOrc(),
                        1 => Monstro.CriarLich(),
                        2 => Monstro.CriarDragão(),
                        _ => Monstro.CriarCavaleiro()
                    };
                }
                else
                {
                    int rolagem = Sorteio.Next(1, 3);
                    MapaFenda[andar, sala] = andar switch
                    {
                        0 => (rolagem == 1) ? Monstro.CriarSlime() : Monstro.CriarRato(),
                        1 => (rolagem == 1) ? Monstro.CriarGoblin() : Monstro.CriarLobo(),
                        2 => (rolagem == 1) ? Monstro.CriarLobo() : Monstro.CriarOrc(),
                        _ => (rolagem == 1) ? Monstro.CriarLich() : Monstro.CriarDragão()
                    };
                }
            }
        }
    }

    public int ObterAndarAtual() { return AndarAtual; }
    public int ObterVitoriasNoAndar() { return VitoriasNoAndar; }
    public Monstro GerarMonstro() { return MapaFenda[AndarAtual - 1, VitoriasNoAndar]; }

    public void ExecutarJornada(Principal jogador, Evoluir sistemaXP)
    {
        Introducao ui = new Introducao();
        bool jogoAtivo = true;

        Console.WriteLine($"[Sistema: Bem-vindo, {jogador.ObterNome()}. Sobreviva aos 4 Andares da Fenda.]\n");

        while (jogoAtivo && jogador.EstaVivo())
        {
            int vitorias = ObterVitoriasNoAndar();
            string proximoDesafio = (vitorias == 4) ? "CHEFE DO ANDAR" : $"Sala ({vitorias + 1}/4)";

            Console.WriteLine("\n════════════════════════════════════════════════════════");
            Console.WriteLine($" ANDAR {ObterAndarAtual()}/4 | Próximo: {proximoDesafio}");
            Console.WriteLine($" {jogador.ObterNome()} (Nível {jogador.ObterNivel()}) - HP: {jogador.ObterHPParcial()}/{jogador.ObterHPTotal()} | Mana: {jogador.ObterMana()}/{jogador.ObterManaTotal()} | XP: {sistemaXP.ObterXPAtual()}/{sistemaXP.ObterXPNecessario()}");
            Console.WriteLine("════════════════════════════════════════════════════════");
            Console.WriteLine(" [1] Avançar na Fenda");
            Console.WriteLine(" [2] Descansar (Recupera 50% de HP e Mana)");
            Console.WriteLine(" [3] Ver Atributos");
            Console.WriteLine(" [4] Ler Registo do Caçador (Ficheiro)");
            Console.WriteLine(" [0] Sair do Jogo");
            Console.Write("Escolha: ");

            string escolha = (Console.ReadLine() ?? "").Trim();

            if (escolha == "1")
            {
                Monstro inimigo = GerarMonstro();
                bool venceu = IniciarCombate(jogador, inimigo, sistemaXP);

                if (!venceu)
                {
                    Console.WriteLine("\nVocê tombou na Fenda... Fim de Jogo.");
                    sistemaXP.RegistarEvento($"[{DateTime.Now:yyyy-MM-dd HH:mm}] {jogador.ObterNome()} foi derrotado no Andar {ObterAndarAtual()} pelo {inimigo.ObterNome()}.");
                    jogoAtivo = false;
                }
                else if (RegistrarVitoriaAndar(jogador, sistemaXP) == 2)
                {
                    jogoAtivo = false;
                }
            }
            else if (escolha == "2")
            {
                jogador.Descansar();
                Console.WriteLine($"\nVocê descansou e recuperou parte das forças! HP: {jogador.ObterHPParcial()}/{jogador.ObterHPTotal()} | Mana: {jogador.ObterMana()}/{jogador.ObterManaTotal()}");
                Thread.Sleep(1000);
            }
            else if (escolha == "3")
            {
                ui.MostrarStatus(jogador, sistemaXP, this);
            }
            else if (escolha == "4")
            {
                sistemaXP.MostrarRegisto();
            }
            else if (escolha == "0")
            {
                Console.WriteLine("Você abandonou a Fenda.");
                sistemaXP.RegistarEvento($"[{DateTime.Now:yyyy-MM-dd HH:mm}] {jogador.ObterNome()} abandonou a Fenda no Andar {ObterAndarAtual()}.");
                jogoAtivo = false;
            }
            else
            {
                Console.WriteLine("Opção inválida.");
            }
        }
    }

    public bool IniciarCombate(Principal jogador, Monstro monstro, Evoluir sistemaXP)
    {
        Console.WriteLine($"\n>>> Um {monstro.ObterNome()} apareceu! (HP: {monstro.ObterHPParcial()}/{monstro.ObterHPTotal()} | Atk: {monstro.ObterAtaque()} | Def: {monstro.ObterDefesa()}) <<<");
        Thread.Sleep(1000);

        while (jogador.EstaVivo() && monstro.EstaVivo())
        {
            Console.WriteLine($"\n[{jogador.ObterNome()}] HP: {jogador.ObterHPParcial()}/{jogador.ObterHPTotal()} | Mana: {jogador.ObterMana()}/{jogador.ObterManaTotal()}");
            Console.WriteLine($"[{monstro.ObterNome()}] HP: {monstro.ObterHPParcial()}/{monstro.ObterHPTotal()}");
            Console.WriteLine("[1] Ataque Básico  |  [2] Golpe Crítico (10 Mana - Dano 2x)");
            Console.Write("Ação: ");
            string acao = (Console.ReadLine() ?? "").Trim();

            int danoCausado;
            if (acao == "2")
            {
                int danoEspecial = jogador.AtaqueEspecial();
                if (danoEspecial == -1)
                {
                    Console.WriteLine("Mana insuficiente! Você realizou um ataque básico.");
                    danoCausado = jogador.Atacar();
                }
                else
                {
                    Console.WriteLine($"{jogador.ObterNome()} usou Golpe Crítico!");
                    danoCausado = danoEspecial;
                }
            }
            else
            {
                danoCausado = jogador.Atacar();
            }

            int hpAntesMonstro = monstro.ObterHPParcial();
            monstro.ReceberDano(danoCausado);
            Console.WriteLine($"Você atacou {monstro.ObterNome()} e causou {hpAntesMonstro - monstro.ObterHPParcial()} de dano!");
            Thread.Sleep(800);

            if (!monstro.EstaVivo())
            {
                Console.WriteLine($"\n{monstro.ObterNome()} foi derrotado!");
                sistemaXP.GanharXP(monstro.ObterXP(), jogador);
                return true;
            }

            int hpAntesJogador = jogador.ObterHPParcial();
            jogador.ReceberDano(monstro.Atacar());
            Console.WriteLine($"{monstro.ObterNome()} contra-atacou e causou {hpAntesJogador - jogador.ObterHPParcial()} de dano em você!");
            Thread.Sleep(800);
        }

        return jogador.EstaVivo();
    }

    public int RegistrarVitoriaAndar(Principal jogador, Evoluir sistemaXP)
    {
        VitoriasNoAndar += 1;

        if (VitoriasNoAndar == 5)
        {
            if (AndarAtual == 4)
            {
                Console.WriteLine("\n=================================================================");
                Console.WriteLine("| [Sistema: O Cavaleiro Caído foi derrotado! Você conquistou a Fenda Suprema!] |");
                Console.WriteLine("=================================================================");
                Console.WriteLine($"{jogador.ObterNome()} retorna à cidade com recursos suficientes para salvar sua irmã");
                Console.WriteLine("e agora é reconhecido como um Caçador além de qualquer Rank.");
                sistemaXP.RegistarEvento($"[{DateTime.Now:yyyy-MM-dd HH:mm}] VITÓRIA! {jogador.ObterNome()} derrotou o Cavaleiro Caído no Nível {jogador.ObterNivel()}.");
                return 2;
            }

            Console.WriteLine($"\n[Sistema: Chefe do Andar {AndarAtual} derrotado! Avançando para o Andar {AndarAtual + 1}...]");
            sistemaXP.RegistarEvento($"[{DateTime.Now:yyyy-MM-dd HH:mm}] {jogador.ObterNome()} concluiu o Andar {AndarAtual}.");
            AndarAtual += 1;
            VitoriasNoAndar = 0;
            Thread.Sleep(2000);
            return 1;
        }

        return 0;
    }
}
