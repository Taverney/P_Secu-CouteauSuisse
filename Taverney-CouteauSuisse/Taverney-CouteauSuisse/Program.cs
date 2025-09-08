using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

///ETML
///Auteur : Benjamin Taverney
///Date : 27.08.2025
///Description : Convertisseur de texte en code morse
///

namespace Taverney_CouteauSuisse
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.CursorVisible = false;

            Console.WriteLine("=== Couteau suisse - Utilitaires ===");
            Console.WriteLine("\n\nChoisissez un outil");
            Console.WriteLine("-------------------");
            Console.WriteLine("1. Convertisseur de texte en code morse");
            Console.WriteLine("2. Convertisseur de bases");
            Console.WriteLine("3. Bientôt disponible...");

            ConsoleKeyInfo myKey;

            myKey = Console.ReadKey(true);

            if (myKey.Key == ConsoleKey.D1) {
                
                Console.Clear();
                Console.CursorVisible = true;
                Morse();
            
            }

            if (myKey.Key == ConsoleKey.D2)
            {

                Console.Clear();
                Console.CursorVisible = true;
                Bases();

            }

        }

        static void Morse() {

            Dictionary<char, string> MorseDictionary = new Dictionary<char, string> {
                {'a', ".-"}, {'b', "-..."}, {'c', "-.-."}, {'d', "-.."}, {'e', "."}, {'f', "..-."}, {'g', "--."}, {'h', "...."},
                {'i', ".."}, {'j', ".---"}, {'k', "-.-"}, {'l', ".-.."}, {'m', "--"}, {'n', "-."}, {'o', "---"}, {'p', ".--."},
                {'q', "--.-"}, {'r', ".-."}, {'s', "..."}, {'t', "-"}, {'u', "..-"}, {'v', "...-"}, {'w', ".--"}, {'x', "-..-"},
                {'y', "-.--"}, {'z', "--.."}, {'0', "-----"}, {'1', ".----"}, {'2', "..---"}, {'3', "...--"}, {'4', "....-"}, {'5', "....."},
                {'6', "-...."}, {'7', "--..."}, {'8', "---.."}, {'9', "----."}, {' ', " // "}
            };

            Console.ForegroundColor = ConsoleColor.White;

            Console.WriteLine("╔══════════════════════════════════════════════════════════╗");
            Console.WriteLine("║      --- Convertisseur de texte en code morse ---        ║");
            Console.WriteLine("║              Réalisé par Benjamin Taverney               ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════╝");

            Console.WriteLine("Veuillez entrer un mot ou une phrase à traduire en morse");
            Console.WriteLine("Les accents ou caractères spéciaux ne sont pas prix en charge !");

            Console.Write("\nVotre texte : "); Console.ForegroundColor = ConsoleColor.Blue;

            string UserText = Console.ReadLine();

            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Traduction : "); Console.ForegroundColor = ConsoleColor.Green;

            string Result = "";

            for (int i = 0; i < UserText.Length; i++)
            {
                bool LastChar = i == UserText.Length - 1;
                char Character = UserText.ToLower()[i];
                char? NextCharacter = null;
                if (!LastChar)
                {
                    NextCharacter = UserText.ToLower()[i + 1];
                }

                Result += MorseDictionary[Character];

                Console.Write(MorseDictionary[Character]);

                if (Character != ' ' && !LastChar && (NextCharacter != null && NextCharacter != ' '))
                {
                    Console.Write(" / ");
                    Result += " / ";
                }

            }

            foreach (char Symbol in Result)
            {

                if (Symbol == '.')
                {
                    Console.Beep(550, 150);
                }

                if (Symbol == '-')
                {
                    Console.Beep(550, 500);
                }

                if (Symbol == '/')
                {
                    Thread.Sleep(1000);
                }

            }

            Console.ForegroundColor = ConsoleColor.Red;

            Console.Write("\n\nAppuyez sur ENTER pour quitter...");

            Console.ReadLine();

        }

        static void Bases() {

            int UserNumber = Convert.ToInt32(Console.ReadLine());
            string Result = "";

            do {

                if (UserNumber % 2 == 0)
                {
                    Result = "0" + Result;
                    UserNumber = UserNumber / 2;

                }

                else if (UserNumber % 2 != 0)
                {
                    Result = "1" + Result;
                    UserNumber = UserNumber / 2;
                }

            } while (UserNumber != 0);

            Console.WriteLine(Result);

            Console.ReadLine();

        }
    }
}

