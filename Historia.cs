using System;
using System.Threading;

class Introducao
{
    private string Nome = "";
    private int jornada;
    private bool aceitouSistema = false;

    public string ObterNome() { return Nome; }
    public int ObterJornada() { return jornada; }
    public bool ObterAceitouSistema() { return aceitouSistema; }

    public void Menu()
    {
        Console.WriteLine("╔════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                   MENU PRINCIPAL                       ║");
        Console.WriteLine("╠════════════════════════════════════════════════════════╣");
        Console.WriteLine("║    [1] Iniciar Jornada                                 ║");
        Console.WriteLine("║    [2] Ver Último Registo de Caçador                   ║");
        Console.WriteLine("║    [0] Finalizar                                       ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════╝");

        string entrada = (Console.ReadLine() ?? "").Trim();
        jornada = int.TryParse(entrada, out int valor) ? valor : -1;
    }

    public void Historia()
    {
        do
        {
            Console.WriteLine("╔═════════════════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                         O Despertar do Caçador Rank E                           ║");
            Console.WriteLine("╚═════════════════════════════════════════════════════════════════════════════════╝");
            Thread.Sleep(1000);

            Console.WriteLine("Um novo aventureiro desperta..........");
            Console.Write("Qual é o seu nome? ");
            Nome = (Console.ReadLine() ?? "").Trim();

            if (string.IsNullOrEmpty(Nome))
            {
                Console.WriteLine("Nome inválido. Digite pelo menos um caractere.");
            }
        } while (string.IsNullOrEmpty(Nome));

        Console.WriteLine("\nEm um mundo onde Fendas se abrem sem aviso e monstros ameaçam a humanidade, o Despertar");
        Console.WriteLine("define o destino de cada Caçador — sua classe e o teto que jamais poderá ultrapassar.\n");
        Thread.Sleep(2000);

        Console.WriteLine($"{Nome} é um Caçador de Rank E, sem classe. Na prática, o mais fraco da cidade. Entra");
        Console.WriteLine("em masmorras de baixo nível apenas para juntar moedas e pagar o tratamento médico da irmã");
        Console.WriteLine("mais nova. Na retaguarda, qualquer corte raso dói mais do que deveria, e os grupos só o");
        Console.WriteLine("aceitam quando falta gente — tratando-o como um estorvo descartável.\n");
        Thread.Sleep(2000);

        Console.WriteLine("Tudo muda numa incursão que parecia rotineira. O chão treme, a saída da masmorra sela-se");
        Console.WriteLine("com um estrondo seco e uma criatura de rank muito superior surge na escuridão. O grupo");
        Console.WriteLine($"entra em pânico para ganhar segundos; quando {Nome} olha para trás, já ficou isolado no");
        Console.WriteLine("corredor principal, com o som de passos pesados a aproximar-se. Encurralado e à beira do");
        Console.WriteLine("colapso, uma voz metálica ecoa apenas dentro da sua cabeça: \n");
        Thread.Sleep(2000);

        Console.WriteLine("╔═════════════════════════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║ [Condições ocultas atendidas. Você adquiriu o direito de se tornar um Jogador.] ║");
        Console.WriteLine("╚═════════════════════════════════════════════════════════════════════════════════╝");
        Thread.Sleep(1000);

        bool opcaoValida = false;
        do
        {
            Console.WriteLine("╔═════════════════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                        [Deseja aceitar? Sim / Não]:                             ║");
            Console.WriteLine("╚═════════════════════════════════════════════════════════════════════════════════╝");
            string resposta = ((Console.ReadLine() ?? "").Trim()).ToLower();
            Thread.Sleep(1500);

            switch (resposta)
            {
                case "s":
                case "sim":
                    aceitouSistema = true;
                    opcaoValida = true;
                    Console.WriteLine("╔═════════════════════════════════════════════════════════════════════════════════╗");
                    Console.WriteLine("║          [Sistema: Contrato aceito. Iniciando despertar do Jogador...]          ║");
                    Console.WriteLine("╚═════════════════════════════════════════════════════════════════════════════════╝");

                    Console.WriteLine($"\nAo aceitar, {Nome} sobrevive de forma inexplicável e percebe que, ao contrário de ");
                    Console.WriteLine("qualquer outro Caçador, os seus atributos não estão presos a um limite fixo. Força, ");
                    Console.WriteLine("agilidade, perceção, mana... tudo pode crescer através de missões diárias, batalhas e");
                    Console.WriteLine("escolhas difíceis. Pior ou melhor: ninguém pode partilhar esse caminho com ele. Se");
                    Console.WriteLine("quiser sobreviver e proteger a irmã, terá de subir sozinho.\n");
                    Thread.Sleep(2000);
                    break;

                case "n":
                case "não":
                case "nao":
                    aceitouSistema = false;
                    opcaoValida = true;
                    Console.WriteLine("Você recusou a missão.");
                    Console.WriteLine("Você morreu...........");
                    break;

                default:
                    Console.WriteLine("Opção inválida. Digite Sim ou Não.");
                    break;
            }
        } while (!opcaoValida);
    }

    public void MostrarStatus(Principal jogador, Evoluir sistemaXP, Fenda fenda)
    {
        Console.WriteLine("\n╔══════════════════════════════════════╗");
        Console.WriteLine($"║ STATUS DE {jogador.ObterNome().ToUpper()}");
        Console.WriteLine("╠══════════════════════════════════════╣");
        Console.WriteLine($"║ Nível:  {jogador.ObterNivel()}");
        Console.WriteLine($"║ XP:     {sistemaXP.ObterXPAtual()} / {sistemaXP.ObterXPNecessario()}");
        Console.WriteLine($"║ HP:     {jogador.ObterHPParcial()} / {jogador.ObterHPTotal()}");
        Console.WriteLine($"║ Mana:   {jogador.ObterMana()} / {jogador.ObterManaTotal()}");
        Console.WriteLine($"║ Ataque: {jogador.ObterAtaque()}");
        Console.WriteLine($"║ Defesa: {jogador.ObterDefesa()}");
        Console.WriteLine($"║ Andar:  {fenda.ObterAndarAtual()} / 4");
        Console.WriteLine("╚══════════════════════════════════════╝");
    }
}
