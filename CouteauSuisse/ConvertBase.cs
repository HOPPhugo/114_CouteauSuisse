///ETML 
///Auteur : Hugo Schweizer 
///Date : 25.11.2026 
///Description : Programme qui permet de faire la convertion entre plusieur base numérique.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Dynamic;
using System.IO.Pipes;
using System.Linq;
using System.Net;
using System.Runtime.Hosting;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace CouteauSuisse
{
    static class ConvertBase
    {
        /// <summary>
        /// Affiche le menu de convertions entre base numériques.
        /// </summary>
        public static void ShowMenu()
        {
            Console.Clear();
            Console.WriteLine("=== Convertisseur de bases ===");
            Console.WriteLine("1. Décimal > Binaire");
            Console.WriteLine("2. Binaire > Décimal");
            Console.WriteLine("3. Binaire > Octal");
            Console.WriteLine("4. Octal > Binaire");
            Console.WriteLine("5. hexadécimal > Décimal");
            Console.WriteLine("6. Décimal > Héxadécimal");
            Console.Write("Veuillez entrer votre choix : ");
            ShowConvertor(Console.ReadLine());
        }

        /// <summary>
        /// Affiche un menu différent selon le choix utilisateur.
        /// </summary>
        /// <param name="userEntry">Choix de l'utilisateur.</param>
        private static void ShowConvertor(string userEntry)
        {
            List<int> binaryResult = new List<int>(); //Permet d'avoir un chiffre de 1 et zéro avec un zéro au début.
            string result = "";
            switch (userEntry)
            {
                case "1": Console.Write("Entrez un nombre décimal : "); 
                    binaryResult = ConvertDecimalToBinary(Console.ReadLine());
                    if (binaryResult != null) { 
                        foreach (int i in binaryResult)
                        {
                            result += i.ToString();
                        } 
                        Console.WriteLine($"Résultat : {result}");
                    }
                    Console.ReadKey();
                    break;
                case "2": Console.Write("Entrez un nombre Binaire : ");
                    double decimalResult = ConvertBinaryToDecimal(Console.ReadLine());
                    if (decimalResult == 123.123)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Vous avez entré autre chose que un chiffre binaire ! (0-9)");
                        Console.ResetColor();
                    }
                    else{
                        Console.WriteLine($"Résultat : {decimalResult}");
                    }
                    Console.ReadKey();
                    break;
                case "3": Console.Write("Entrez un nombre Binaire : ");
                    double octalResult = ConvertBinaryToOctal(Console.ReadLine());
                    if (octalResult == 123.123)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Vous avez entré autre chose que un chiffre binaire ! (0 || 1)");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"Résultat : {octalResult}");
                    }
                    Console.ReadKey();
                    break;
                case "4": Console.Write("Entrez un nombre Octal : ");
                    double binaryDouble = ConvertOctalToBinary(Console.ReadLine());
                    if (binaryDouble == 123.123)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Vous avez entré autre chose que un chiffre binaire ! (0 || 1)");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"Résultat : {binaryDouble}");
                    }
                    Console.ReadKey();
                    break;
                case "5": Console.Write("Entrez un nombre Hexadécimal : "); double answer = ConvertHexaToDecimal(Console.ReadLine());
                    if (answer == 123.123)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Vous avez entré autre chose que un chiffre Hexadecimal ! (0-9 || A-F)");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"Résultat : {answer}");
                    }
                    Console.ReadKey();
                        break;
                case "6": Console.Write("Entrez un nombre Décimal : "); string asnwer = ConvertDecimalToHexa(Console.ReadLine()); 
                    if (asnwer == "123.123")
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Vous avez entré autre chose que un chiffre Decimal ! (0-9)");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"Résultat : {asnwer}");
                    }
                    Console.ReadKey();
                    break;
            }
        }

        /// <summary>
        /// Convertit un chiffre décimal en binaire.
        /// </summary>
        /// <param name="entry">Chiffre décimal à convertir</param>
        /// <returns>Une liste avec chaque byte du chiffre binaire.</returns>
        private static List<int> ConvertDecimalToBinary(string entry)
        {
            bool isDigit = false; //Permet de vérifier que l'entrée est bien un chiffre et non des lettres.
            int userEntry = 0;
            try
            {
                userEntry = int.Parse(entry);
                isDigit = true;
            }
            catch (FormatException) //Catch si l'entrée n'est pas un chiffre
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ceci n'est pas un chiffre Décmial ! (0-9)");
                Console.ResetColor();

            }
            if (isDigit)
            {
                List<int> binaryResult = new List<int>();
                bool progress = true;
                while (progress)
                {
                    binaryResult.Insert(0, userEntry % 2);

                    userEntry = userEntry / 2;
                    progress = !(userEntry == 0);

                }
                return binaryResult;
            }
            return null;

        }

        /// <summary>
        /// Converti du binaire en décimal
        /// </summary>
        /// <param name="entry">binaire à convertir</param>
        /// <returns>un double du binaire converti en décimal</returns>
        private static double ConvertBinaryToDecimal(string entry)
        {
            double exposant = entry.Count() - 1;
            double decimalResult = 0;
            //Try and catch si crash avec un char
            foreach (char b in entry)
            {
                if (b == '1')
                {
                    decimalResult += Math.Pow(2, exposant);
                }
                if (b != '1' && b != '0')
                {
                    return 123.123;
                }
                exposant--;
            }
            return decimalResult;
        }

        /// <summary>
        /// Converti le binair en octal
        /// </summary>
        /// <param name="entry">chiffre binair</param>
        /// <returns>Un double du chiffre binair converti en octal</returns>
        private static double ConvertBinaryToOctal(string entry)
        {
            string resultAdd = "0";
            string myEntry = entry;
            int zeroSupp = 3 - (myEntry.Length % 3); //Permet de connaitre le nombre de zéro à ajouter 
            if (zeroSupp == 3)
                zeroSupp = 0;
            for (int i = 0; i < zeroSupp; i++)
            {
                myEntry = myEntry.Insert(0, "0");
            }

            string actualBinary = "";
            List<double> numbers = new List<double>();

            for (int i = 0; i < myEntry.Length; i++)
            {
                if ((i+1)%3 != 0)
                {
                    actualBinary += myEntry[i];
                }
                else
                {
                    actualBinary += myEntry[i];
                    numbers.Add(ConvertBinaryToDecimal(actualBinary));
                    actualBinary = "";
                }
            }

            foreach (double d in numbers)
            {
                if (d == 123.123)
                {
                    return 123.123;
                }
                resultAdd += d;
            }
            return Double.Parse(resultAdd);
            
        }

        /// <summary>
        /// Converti un chiffre octal en binair.
        /// </summary>
        /// <param name="entry">chiffre octal à convertir</param>
        /// <returns>Un double du chiffre octal converti en binair.</returns>
        private static double ConvertOctalToBinary(string entry)
        {
            string result = "";
            List<int> bytes = new List<int>();
            int zero = 0;
            foreach (char c in entry)
            {
                List<int> actualBytes = new List<int>();
                actualBytes = ConvertDecimalToBinary("" + c);
                if (actualBytes.Count() < 3)
                {
                    zero = 3 - (actualBytes.Count()% 3);
                }
                for (int i = 0; i < zero; i++)
                {
                    actualBytes.Insert(0, 0);
                }
                foreach (int i in actualBytes)
                {
                    bytes.Add(i);
                }

            }
            foreach (int i in bytes)
            {
                result += i.ToString();
            }
                return Double.Parse(result); 

        }

        /// <summary>
        /// Converti un chiffre hexadécimal en décimal
        /// </summary>
        /// <param name="entry">Chiffre hexadécimal</param>
        /// <returns>Un double du chiffre hexadécimal converti en décimal</returns>
        private static double ConvertHexaToDecimal(string entry)
        {
            double rep = 0;
            int exposant = entry.Length - 1;
            foreach (char c in entry)
            {
                if (char.IsLetter(c)) // vérifie si c'est une lettre ou un chiffre.
                {
                    switch (c)
                    {
                        case 'A': rep += 10 * Math.Pow(16, exposant); break;
                        case 'B': rep += 11 * Math.Pow(16, exposant); break;
                        case 'C': rep += 12 * Math.Pow(16, exposant); break;
                        case 'D': rep += 13 * Math.Pow(16, exposant); break;
                        case 'E': rep += 14 * Math.Pow(16, exposant); break;
                        case 'F': rep += 15 * Math.Pow(16, exposant); break;
                            default: return 123.123;
                    }
                    exposant--;
                }
                else
                { 
                    if ((int)char.GetNumericValue(c) >= 10) //Permet d'avoir la convertion réel du string en int (sant que ça donne le code du char).
                    {
                        return 123.123; //Permet d'exprimer une erreur.
                    }
                    rep += ((double)char.GetNumericValue(c)) * (Math.Pow(16, exposant));
                    exposant--;
                }
            }
            return rep;

        }

        /// <summary>
        /// Converti un chiffre décimal en hexadécimal
        /// </summary>
        /// <param name="entry">Chiffre décimal</param>
        /// <returns>Un string du chiffre décimal converti en hexadécimal</returns>
        private static string ConvertDecimalToHexa(string entry)
        {
            string result = "";
            int value = 0;
            try
            {
                value = int.Parse(entry); 
            }
            catch (FormatException) //Catch si une lettre est dans l'entrée du user.
            {
                return "123.123"; //Exprime une erreur.
            }
            List<string> bytes = new List<string>();
            bool process = true;
            while (process)
            {
                if (value != 0)
                {
                    if (value % 16 < 10){
                        bytes.Insert(0, (value % 16).ToString());
                    }
                    else
                    {
                        switch (value % 16)
                        {
                            case 10: bytes.Insert(0, "A"); break;
                            case 11: bytes.Insert(0, "B"); break;
                            case 12: bytes.Insert(0, "C"); break;
                            case 13: bytes.Insert(0, "D"); break;
                            case 14: bytes.Insert(0, "E"); break;
                            case 15: bytes.Insert(0, "F"); break;
                            default:  return "123.123";
                        }
                    }
                    value = value / 16;
                }
                else{
                    process = false;
                }

            }
            foreach (string s in bytes)
            {
                result += s;
            }
            return result;



        }
    }
}
