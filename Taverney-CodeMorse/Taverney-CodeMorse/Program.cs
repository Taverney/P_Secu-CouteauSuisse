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


namespace Taverney_CodeMorse
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Dictionary<char, string> MorseDictionary = new Dictionary<char, string> {
                {'a', ".-"}, {'b', "-..."}, {'c', "-.-."}, {'d', "-.."}, {'e', "."}, {'f', "..-."}, {'g', "--."}, {'h', "...."},
                {'i', ".."}, {'j', ".---"}, {'k', "-.-"}, {'l', ".-.."}, {'m', "--"}, {'n', "-."}, {'o', "---"}, {'p', ".--."},
                {'q', "--.-"}, {'r', ".-."}, {'s', "..."}, {'t', "-"}, {'u', "..-"}, {'v', "...-"}, {'w', ".--"}, {'x', "-..-"},
                {'y', "-.--"}, {'z', "--.."}, {'0', "-----"}, {'1', ".----"}, {'2', "..---"}, {'3', "...--"}, {'4', "....-"}, {'5', "....."},
                {'6', "-...."}, {'7', "--..."}, {'8', "---.."}, {'9', "----."}, {' ', " / "}
            };
            
            Console.ForegroundColor = ConsoleColor.White;

            Console.WriteLine("╔══════════════════════════════════════════════════════════╗");
            Console.WriteLine("║      --- Convertisseur de texte en code morse ---        ║");
            Console.WriteLine("║              Réalisé par Benjamin Taverney               ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════╝");

            Console.WriteLine("Veuillez entrer un mot ou une phrase à traduire en morse");
            Console.WriteLine("Les accents ou caractères spéciaux ne sont pas prix en charge !");

            Console.Write("\nVotre texte : "); Console.ForegroundColor = ConsoleColor.Blue;
            
            string Usertext = Console.ReadLine();

            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Traduction : "); Console.ForegroundColor = ConsoleColor.Green;

            string Result = "";

            for (int i = 0; i < Usertext.Length; i++) {
                bool lastChar = i == Usertext.Length - 1;
                char character = Usertext.ToLower()[i];
                char ? nextCharacter = null;
                if (!lastChar) {
                    nextCharacter = Usertext.ToLower()[i + 1];
                }

                Result += MorseDictionary[character];

                Console.Write(MorseDictionary[character]);

                if (character != ' ' && !lastChar && (nextCharacter != null && nextCharacter != ' '))
                {
                    Console.Write(" ");
                    Result += " ";
                }

            }

            foreach (char Symbol in Result) {

                if (Symbol == '.')
                {
                    Console.Beep(550, 150);
                }

                if (Symbol == '-')
                {
                    Console.Beep(550, 500);
                }

                if (Symbol == ' ')
                {
                    Thread.Sleep(1000);
                }

            }

            Console.ForegroundColor = ConsoleColor.Red;

            Console.Write("\n\nAppuyez sur ENTER pour quitter...");

            Console.ReadLine();
        }
    }
}

