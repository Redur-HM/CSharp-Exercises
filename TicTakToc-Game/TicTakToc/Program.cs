namespace TicTakToc
{
    internal class Program
    {
        static int Position(string wer)
        {
            int zahl;
            bool gult= true;
            do
            {
                Console.Write("Spieler {0} wähle deine Position 0-8 aus: ", wer);
                gult = int.TryParse(Console.ReadLine(), out zahl);

            } while (!gult || zahl < 0 || zahl > 8 ); 
            return zahl;

        }
        static void Main(string[] args)
        {
            Console.WriteLine("Willkommen zu Tic Tac Toe");
            string[] spielfeld = { " ", " ", " ", " ", " ", " ", " ", " ", " " };

            string player1 = "X";
            string player2 = "O";
            bool check = false;
            for (int i = 0; i < 9; i++)
            {
                if(i%2 == 0)
                {
                    SpielfeldZeichnen(spielfeld);
                    int feld = Position(player1);
                    while (spielfeld[feld] != " ")
                    {
                        Console.WriteLine("Dieses Feld ist schon belegt");
                        feld = Position(player1);
                    }
                    spielfeld[feld] = player1; 

                }
                else if(i % 2 == 1)
                {
                    SpielfeldZeichnen(spielfeld);
                    int feld = Position(player2);
                    while (spielfeld[feld] != " ")
                    {
                        Console.WriteLine("Dieses Feld ist schon belegt");
                        feld = Position(player2);
                    }
                    spielfeld[feld] = player2;

                }
                if(i>= 4)
                {
                    if (PruefeSieg(spielfeld, player1))
                    {
                        Console.WriteLine($"Spieler {player1} hat gewonnen!");
                        SpielfeldZeichnen(spielfeld);
                        check = true;
                        break;
                    }
                    else if (PruefeSieg(spielfeld, player2))
                    {
                        Console.WriteLine($"Spieler {player2} hat gewonnen!");
                        SpielfeldZeichnen(spielfeld);
                        check = true;
                        break;
                    }

                }

            }//ENDE for
            if (!check)
            {
                Console.WriteLine("Unentschieden");
                SpielfeldZeichnen(spielfeld);
            }
        }
        static void SpielfeldZeichnen(string[] spielfeld)
        {
            for( int i= 0; i< spielfeld.Length ; i++)
            {
                if(i==2 || i== 5)
                {
                    Console.WriteLine(spielfeld[i]);
                    Console.WriteLine("-----");
                }
                else if(i == 8)
                    Console.WriteLine(spielfeld[i]);
                else
                    Console.Write(spielfeld[i] + "|");
            }
        }
        static bool PruefeSieg(string[] spielfeld, string spieler)
        {
            if (
                            (spielfeld[0] == spieler && spielfeld[1] == spieler && spielfeld[2] == spieler) ||
                            (spielfeld[3] == spieler && spielfeld[4] == spieler && spielfeld[5] == spieler) ||
                            (spielfeld[6] == spieler && spielfeld[7] == spieler && spielfeld[8] == spieler) ||
                            (spielfeld[0] == spieler && spielfeld[4] == spieler && spielfeld[8] == spieler) ||
                            (spielfeld[0] == spieler && spielfeld[3] == spieler && spielfeld[6] == spieler) ||
                            (spielfeld[1] == spieler && spielfeld[4] == spieler && spielfeld[7] == spieler) ||
                            (spielfeld[2] == spieler && spielfeld[5] == spieler && spielfeld[8] == spieler) ||
                            (spielfeld[2] == spieler && spielfeld[4] == spieler && spielfeld[6] == spieler))
            {
                return true;
            }
            else
                return false;
        }
    }
}
