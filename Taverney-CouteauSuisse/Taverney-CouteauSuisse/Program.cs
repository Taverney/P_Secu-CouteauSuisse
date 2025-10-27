using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.IO;

///ETML
///Auteur : Benjamin Taverney
///Date : 27.08.2025
///Description : Couteau suisse comprenant divers utilitaires comme un convertisseur de texte en morse, un convertisseur de bases et un outil de stéganographie
///

namespace Taverney_CouteauSuisse
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.CursorVisible = false;

            Console.WriteLine("╔══════════════════════════════════════════════════════════╗");
            Console.WriteLine("║          --- Couteau suisses - Utilitaires ---           ║");
            Console.WriteLine("║              Réalisé par Benjamin Taverney               ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════╝");
            Console.WriteLine("\n\nChoisissez un outil");
            Console.WriteLine("-------------------");
            Console.WriteLine("1. Convertisseur de texte en code morse");
            Console.WriteLine("2. Convertisseur de bases");
            Console.WriteLine("3. Stéganographie");

            ConsoleKeyInfo choiceKey;

            choiceKey = Console.ReadKey(true);

            if (choiceKey.Key == ConsoleKey.D1)
            {
                Console.Clear();
                Morse();
            }

            if (choiceKey.Key == ConsoleKey.D2)
            {
                Console.Clear();
                Bases();
            }

            if (choiceKey.Key == ConsoleKey.D3)
            {
                Console.Clear();
                Stéganographie();
            }
        }

        static void Morse()
        {
            Dictionary<char, string> morseDictionary = new Dictionary<char, string> {
                {'a', ".-"}, {'b', "-..."}, {'c', "-.-."}, {'d', "-.."}, {'e', "."}, {'f', "..-."}, {'g', "--."}, {'h', "...."},
                {'i', ".."}, {'j', ".---"}, {'k', "-.-"}, {'l', ".-.."}, {'m', "--"}, {'n', "-."}, {'o', "---"}, {'p', ".--."},
                {'q', "--.-"}, {'r', ".-."}, {'s', "..."}, {'t', "-"}, {'u', "..-"}, {'v', "...-"}, {'w', ".--"}, {'x', "-..-"},
                {'y', "-.--"}, {'z', "--.."}, {'0', "-----"}, {'1', ".----"}, {'2', "..---"}, {'3', "...--"}, {'4', "....-"},
                {'5', "....."}, {'6', "-...."}, {'7', "--..."}, {'8', "---.."}, {'9', "----."}, {' ', " // "}
            };

            Console.Clear();
            Console.CursorVisible = true;

            Console.WriteLine("=== Convertisseur de texte en code morse ===");

            Console.WriteLine("\n\nVeuillez entrer un mot ou une phrase à traduire en morse");
            Console.WriteLine("Les accents ou caractères spéciaux ne sont pas pris en charge !");

            Console.Write("\nVotre texte : "); Console.ForegroundColor = ConsoleColor.Blue;

            string userText = Console.ReadLine();

            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Traduction : "); Console.ForegroundColor = ConsoleColor.Green;

            string Result = "";

            for (int i = 0; i < userText.Length; i++)
            {
                bool lastChar = i == userText.Length - 1;
                char Character = userText.ToLower()[i];
                char? nextCharacter = null;
                
                if (!lastChar)
                {
                    nextCharacter = userText.ToLower()[i + 1];
                }

                Result += morseDictionary[Character];

                Console.Write(morseDictionary[Character]);

                if (Character != ' ' && !lastChar && (nextCharacter != null && nextCharacter != ' '))
                {
                    Console.Write(" / ");
                    Result += " / ";
                }
            }

            foreach (char Symbol in Result)
            {
                if (Symbol == '.')
                {
                    Console.Beep(550, 200);
                }

                if (Symbol == '-')
                {
                    Console.Beep(550, 500);
                }

                if (Symbol == '/')
                {
                    Thread.Sleep(800);
                }
            }

            Console.WriteLine();
            QuitterRelancer(Morse);
        }

        static void Bases()
        {
            Console.WriteLine("=== Convertisseur de bases ===");
            Console.WriteLine("\n\nChoisissez le type de conversion");
            Console.WriteLine("--------------------------------");
            Console.WriteLine("1. Décimal --> Binaire");
            Console.WriteLine("2. Binaire --> Décimal");
            Console.WriteLine("3. Binaire --> Octal");
            Console.WriteLine("4. Octal --> Binaire");
            Console.WriteLine("5. Binaire --> Hexadécimal");
            Console.WriteLine("6. Hexadécimal --> Binaire");

            ConsoleKeyInfo baseKey;

            baseKey = Console.ReadKey(true);

            if (baseKey.Key == ConsoleKey.D1)
            {
                Console.Clear();
                Console.CursorVisible = true;

                Console.WriteLine("=== Convertisseur décimal à binaire ===");
                Console.Write("\nEntrez un nombre en décimal : ");
                
                Console.ForegroundColor = ConsoleColor.Blue;
                
                int userNumber = Convert.ToInt32(Console.ReadLine());
                string Result = "";

                do
                {
                    if (userNumber % 2 == 0)
                    {
                        Result = "0" + Result;
                        userNumber = userNumber / 2;
                    }

                    else if (userNumber % 2 != 0)
                    {
                        Result = "1" + Result;
                        userNumber = userNumber / 2;
                    }

                } while (userNumber != 0);

                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("Résulat en binaire : ");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write(Result);

                Console.WriteLine();
                QuitterRelancer(Bases);
            }

            if (baseKey.Key == ConsoleKey.D2)
            {
                Console.Clear();
                Console.CursorVisible = true;

                Console.WriteLine("=== Convertisseur binaire à décimal ===");
                Console.Write("\nEntrez un nombre en binaire : ");
                
                Console.ForegroundColor = ConsoleColor.Blue;
                
                string userNumber = Convert.ToString(Console.ReadLine());
                int Result = 0;

                int i = 0;

                foreach (char Number in userNumber.Reverse())
                {
                    Result += Int32.Parse(Number.ToString()) * (int)Math.Pow(2, i);
                    i++;
                }

                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("Résulat en décimal : ");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write(Result.ToString());

                Console.WriteLine();
                QuitterRelancer(Bases);
            }

            if (baseKey.Key == ConsoleKey.D3)
            {
                Console.Clear();
                Console.CursorVisible = true;

                Console.WriteLine("=== Convertisseur binaire à octal ===");
                Console.Write("\nEntrez un nombre en binaire : ");
                
                Console.ForegroundColor = ConsoleColor.Blue;
                
                string userNumber = Convert.ToString(Console.ReadLine());
                int Result = 0;
                string Result2 = "";
                int Reste = 0;

                int i = 0;

                foreach (char Number in userNumber.Reverse())
                {
                    Result += Int32.Parse(Number.ToString()) * (int)Math.Pow(2, i);
                    i++;
                }

                do
                {
                    Reste = Result % 8;
                    Result = Result / 8;
                    Result2 = Reste + Result2;

                } while (Result != 0);

                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("Résulat en octal : ");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write(Result2.ToString());

                Console.WriteLine();
                QuitterRelancer(Bases);
            }

            if (baseKey.Key == ConsoleKey.D4)
            {
                Console.Clear();
                Console.CursorVisible = true;

                Console.WriteLine("=== Convertisseur octal à binaire ===");
                Console.Write("\nEntrez un nombre en octal : ");
                
                Console.ForegroundColor = ConsoleColor.Blue;
                
                string userNumber = Convert.ToString(Console.ReadLine());
                int Result = 0;
                string Result2 = "";
                int i = 0;

                foreach (char Number in userNumber.Reverse())
                {
                    Result += Int32.Parse(Number.ToString()) * (int)Math.Pow(8, i);
                    i++;
                }
                
                do
                {
                    if (Result % 2 == 0)
                    {
                        Result2 = "0" + Result2;
                        Result = Result / 2;
                    }

                    else if (Result % 2 != 0)
                    {
                        Result2 = "1" + Result2;
                        Result = Result / 2;
                    }

                } while (Result != 0);

                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("Résulat en binaire : ");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write(Result2);

                Console.WriteLine();
                QuitterRelancer(Bases);
            }

            if (baseKey.Key == ConsoleKey.D5)
            {
                Console.Clear();
                Console.CursorVisible = true;

                Console.WriteLine("=== Convertisseur binaire à hexadécimal ===");
                Console.Write("\nEntrez un nombre en binaire : ");

                Console.ForegroundColor = ConsoleColor.Blue;

                string userNumber = Convert.ToString(Console.ReadLine());
                int Result = 0;
                string Result2 = "";
                int Reste = 0;
                int i = 0;

                foreach (char Number in userNumber.Reverse())
                {
                    Result += Int32.Parse(Number.ToString()) * (int)Math.Pow(2, i);
                    i++;
                }

                do
                {
                    Reste = Result % 16;
                    Result = Result / 16;

                    if (Reste >= 10)
                    {
                        switch (Reste)
                        {
                            case 10: Result2 = "A" + Result2; break;
                            case 11: Result2 = "B" + Result2; break;
                            case 12: Result2 = "C" + Result2; break;
                            case 13: Result2 = "D" + Result2; break;
                            case 14: Result2 = "E" + Result2; break;
                            case 15: Result2 = "F" + Result2; break;
                        }
                    }

                    else
                    {
                        Result2 = Reste + Result2;
                    }

                } while (Result != 0);

                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("Résulat en hexadécimal : ");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write(Result2.ToString());

                Console.WriteLine();
                QuitterRelancer(Bases);
            }

            if (baseKey.Key == ConsoleKey.D6)
            {
                Console.Clear();
                Console.CursorVisible = true;

                Console.WriteLine("=== Convertisseur hexadécimal à binaire ===");
                Console.Write("\nEntrez un nombre en hexadécimal : ");

                Console.ForegroundColor = ConsoleColor.Blue;

                string userNumber = Console.ReadLine().ToUpper();
                int Result = 0;
                string Result2 = "";
                int i = 0;

                foreach (char Number in userNumber.Reverse())
                {
                    int Value = 0;

                    if (char.IsDigit(Number))
                    {
                        Value = Int32.Parse(Number.ToString());
                    }

                    else
                    {
                        switch (Number)
                        {
                            case 'A': Value = 10; break;
                            case 'B': Value = 11; break;
                            case 'C': Value = 12; break;
                            case 'D': Value = 13; break;
                            case 'E': Value = 14; break;
                            case 'F': Value = 15; break;
                        }
                    }

                    Result += Value * (int)Math.Pow(16, i);
                    i++;
                }

                do
                {
                    if (Result % 2 == 0)
                    {
                        Result2 = "0" + Result2;
                        Result = Result / 2;
                    }

                    else
                    {
                        Result2 = "1" + Result2;
                        Result = Result / 2;
                    }

                } while (Result != 0);

                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("Résultat en binaire : ");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write(Result2);

                Console.WriteLine();
                QuitterRelancer(Bases);
            }
        }

        static void Stéganographie()
        {
            Console.WriteLine("=== Stéganographie ===");
            Console.WriteLine("\n\nChoisissez un outil");
            Console.WriteLine("-----------------------");
            Console.WriteLine("1. Encoder (Cacher un message)");
            Console.WriteLine("2. Décoder (Extraire un message caché)");

            ConsoleKeyInfo steganoKey;

            steganoKey = Console.ReadKey(true);

            if (steganoKey.Key == ConsoleKey.D1)
            {
                Console.Clear();
                Console.CursorVisible = true;

                Dictionary<char, string> morseDictionary = new Dictionary<char, string> {
                {'a', ".-"}, {'b', "-..."}, {'c', "-.-."}, {'d', "-.."}, {'e', "."}, {'f', "..-."}, {'g', "--."}, {'h', "...."},
                {'i', ".."}, {'j', ".---"}, {'k', "-.-"}, {'l', ".-.."}, {'m', "--"}, {'n', "-."}, {'o', "---"}, {'p', ".--."},
                {'q', "--.-"}, {'r', ".-."}, {'s', "..."}, {'t', "-"}, {'u', "..-"}, {'v', "...-"}, {'w', ".--"}, {'x', "-..-"},
                {'y', "-.--"}, {'z', "--.."}, {'0', "-----"}, {'1', ".----"}, {'2', "..---"}, {'3', "...--"}, {'4', "....-"},
                {'5', "....."}, {'6', "-...."}, {'7', "--..."}, {'8', "---.."}, {'9', "----."}, {' ', "/"}
                };

                string filePath = "C:/Users/Benjamin Taverney/Desktop/stegano.txt";
                string Result = "";

                Console.WriteLine("=== Encoder du texte ===");

                string textePorteur = "";

                do
                {
                    Console.Write("\nEntrez un texte porteur : ");
                    Console.ForegroundColor = ConsoleColor.Blue;
                    textePorteur = Console.ReadLine();
                    Console.ForegroundColor = ConsoleColor.White;

                    if (string.IsNullOrWhiteSpace(textePorteur))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nAttention, le texte porteur ne peut pas être vide ! Veuillez réessayer...");
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                } while (string.IsNullOrWhiteSpace(textePorteur));


                string secretText = "";

                do
                {
                    Console.Write("Entrez le message secret : ");
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    secretText = Console.ReadLine();
                    Console.ForegroundColor = ConsoleColor.White;

                    if (string.IsNullOrWhiteSpace(secretText))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nAttention, vous devez spécifier un message secret ! Veuillez réessayer...\n");
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                } while (string.IsNullOrWhiteSpace(secretText));

                for (int i = 0; i < secretText.Length; i++)
                {
                    bool lastChar = i == secretText.Length - 1;
                    char Character = secretText.ToLower()[i];
                    char? nextCharacter = null;
                    if (!lastChar)
                    {
                        nextCharacter = secretText.ToLower()[i + 1];
                    }

                    Result += morseDictionary[Character];

                    if (Character != ' ' && !lastChar && (nextCharacter != null && nextCharacter != ' '))
                    {
                        Console.Write(" ");
                        Result += " ";
                    }
                }

                string Result2 = "";

                foreach (char character in Result)
                {
                    if (character == '.')
                    {
                        Result2 += "\u200B";
                    }

                    else if (character == '-')
                    {
                        Result2 += "\u200C";
                    }

                    else if (character == ' ')
                    {
                        Result2 += "\u200D";
                    }

                    else if (character == '/')
                    {
                        Result2 += "\u2060";
                    }
                }

                string Result3 = "";
                int Position = 0;
                
                for (int i = 0; i < textePorteur.Length; i++)
                {
                    Result3 += textePorteur[i];

                    if (Position < Result2.Length)
                    {
                        Result3 += Result2[Position];
                        Position++;
                    }
                }

                if (Position < Result2.Length)
                {
                    Result3 += Result2.Substring(Position);
                }

                File.WriteAllText(filePath, Result3);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("\nLe fichier stegano.txt a correctement été créé !");
                Console.ForegroundColor = ConsoleColor.White;

                Console.WriteLine();
                QuitterRelancer(Stéganographie);
            }

            if (steganoKey.Key == ConsoleKey.D2)
            {
                Console.Clear();
                Console.CursorVisible = true;

                Dictionary<string, char> morseDictionary = new Dictionary<string, char> {
                    {".-", 'a'}, {"-...", 'b'}, {"-.-.", 'c'}, {"-..", 'd'}, {".", 'e'}, {"..-.", 'f'}, {"--.", 'g'}, {"....", 'h'},
                    {"..", 'i'}, {".---", 'j'}, {"-.-", 'k'}, {".-..", 'l'}, {"--", 'm'}, {"-.", 'n'}, {"---", 'o'}, {".--.", 'p'},
                    {"--.-", 'q'}, {".-.", 'r'}, {"...", 's'}, {"-", 't'}, {"..-", 'u'}, {"...-", 'v'}, {".--", 'w'}, {"-..-", 'x'},
                    {"-.--", 'y'}, {"--..", 'z'}, {"-----", '0'}, {".----", '1'}, {"..---", '2'}, {"...--", '3'}, {"....-", '4'},
                    {".....", '5'}, {"-....", '6'}, {"--...", '7'}, {"---..", '8'}, {"----.", '9'}, {"/", ' '}
                };

                Console.WriteLine("=== Décoder un message caché ===");

                string filePath = "";

                do
                {
                    Console.Write("\nEntrez le chemin du fichier contenant le message secret : ");
                    Console.ForegroundColor = ConsoleColor.Blue;
                    filePath = Console.ReadLine();
                    Console.ForegroundColor = ConsoleColor.White;

                    if (string.IsNullOrWhiteSpace(filePath))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nVeuillez spécifier un chemin pour continuer !");
                        Console.ForegroundColor = ConsoleColor.White;
                        continue;
                    }

                    if (!File.Exists(filePath))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nFichier introuvable ! Veuillez vérifier le chemin et réessayer...");
                        Console.ForegroundColor = ConsoleColor.White;
                        filePath = "";
                    }

                } while (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath));

                string Result = "";

                foreach (char Character in File.ReadAllText(filePath))
                {
                    if (Character == '\u200B')
                    {
                        Result += ".";
                    }

                    else if (Character == '\u200C')
                    {
                        Result += "-";
                    }

                    else if (Character == '\u200D')
                    {
                        Result += " ";
                    }

                    else if (Character == '\u2060')
                    {
                        Result += "/";
                    }
                }

                string Result2 = "";
                string[] motsMorse = Result.Split('/');
                
                foreach (string mot in motsMorse)
                {
                    string[] lettresMorse = mot.Trim().Split(' ');
                    
                    foreach (string lettre in lettresMorse)
                    {
                        if (morseDictionary.ContainsKey(lettre))
                            Result2 += morseDictionary[lettre];
                    }

                    Result2 += " ";
                }

                Console.Write("Message caché : ");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write(Result2.Trim());
                Console.ForegroundColor = ConsoleColor.White;

                Console.WriteLine();
                QuitterRelancer(Stéganographie);
            }
        }

        static void QuitterRelancer (Action relaunchTool)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nESC --> Quitter le couteau suisse");
            Console.WriteLine("ESPACE --> Relancer l'outil");
            Console.WriteLine("ENTER --> Retourner au menu principal du couteau suisse");

            Console.CursorVisible = false;
            Console.ForegroundColor = ConsoleColor.White;

            ConsoleKeyInfo endKey;
            endKey = Console.ReadKey(true);

            if (endKey.Key == ConsoleKey.Escape)
            {
                Environment.Exit(0);
            }

            else if (endKey.Key == ConsoleKey.Spacebar)
            {
                Console.Clear();
                relaunchTool();
            }

            else if (endKey.Key == ConsoleKey.Enter)
            {
                Console.Clear();
                Main(null);
            }

            else
            {
                QuitterRelancer(relaunchTool);
            }
        }
    }
}

