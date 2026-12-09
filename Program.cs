using System;

class Program
{
    static void Main()
    {
        Introducao intro = new Introducao();
        Evoluir sistemaXP = new Evoluir();
        Fenda fenda = new Fenda();

        int opcao = -1;
        while (opcao != 0)
        {
            intro.Menu();
            opcao = intro.ObterJornada();

            if (opcao == 1)
            {
                intro.Historia();
                string nomeJogador = intro.ObterNome();

                if (!intro.ObterAceitouSistema())
                {
                    sistemaXP.RegistarEvento($"[{DateTime.Now:yyyy-MM-dd HH:mm}] {nomeJogador} recusou o Sistema e pereceu.");
                    break;
                }

                Principal jogador = new Principal(nomeJogador, 25, 20, 5, 1, 1);
                sistemaXP.RegistarEvento($"[{DateTime.Now:yyyy-MM-dd HH:mm}] Jornada iniciada por {jogador.ObterNome()} (Nível {jogador.ObterNivel()}).");

                fenda.ExecutarJornada(jogador, sistemaXP);
                break;
            }
            else if (opcao == 2)
            {
                sistemaXP.MostrarRegisto();
            }
            else if (opcao == 0)
            {
                Console.WriteLine("Finalizando...");
            }
            else
            {
                Console.WriteLine("Opção inválida. Tente novamente.");
            }
        }
    }
}
