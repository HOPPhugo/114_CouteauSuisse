using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace CouteauSuisse
{
    static class Steganographie
    {
        static public void ShowMenu()
        {
            Console.Clear();
            Console.ResetColor();
            Console.Write(@"=== Stéganographie === 
1. Encoder (Cacher un message) 
2. Décoder (Extraire un message caché) 
Veuillez entrer votre choix : ");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.WriteLine("Texte porteur (ce que l'on verra) : ");
                string textVisibleUser = Console.ReadLine();
                Console.WriteLine("Message secret à cacher (A-Z et espace) : ");
                string textHideUser = Console.ReadLine();
                if (Encode(textVisibleUser, textHideUser))
                {
                    Console.WriteLine("Le texte avec stéganographie a été sauvegardé dans le fichier stegano.txt ");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Une erreure à survenue lord de la stéganographie, sois vous y avez mis un charcater non pris en charge sois un problème de notre côté.");
                    Console.ResetColor();
                    Console.ReadKey();
                }
                Console.ReadKey();
            }
            else if (choice == "2")
            {
                Console.WriteLine("Text contenant un message caché : ");
                string réponse = Decode(Console.ReadLine());
                if (réponse == "123.123")
                {
                    Console.ForegroundColor= ConsoleColor.Red;
                    Console.WriteLine("Fichier introuvalbe !");
                    Console.ResetColor();   
                }
                else
                {
                    Console.WriteLine($"Voici le text caché décodé : {réponse}");
                }
                Console.ReadKey();
            }



        }
        static bool Encode(string visibleText, string hideText)
        {
            string morse = MorseCode.ConvertToMorseCodeEntry(hideText);
            string hideTextMorse = "";
            string answer = "";
            foreach (char c in morse){
                switch(c){

                    case '-':  hideTextMorse += "\u200c"; break;

                    case '.' : hideTextMorse += "\u200B"; break;
                            
                    case ' ' : hideTextMorse += "\u200D"; break;
                            
                    case '/' : hideTextMorse += "\u2060"; break;

                    default: return false;
                    
                }
            }

            int position = visibleText.Length /2;

            answer = visibleText;
            answer = answer.Insert(position, hideTextMorse);
            

            File.WriteAllText("./stegano.txt", answer);
            return true;
        }

        static string Decode(string path)
        {
            string text = "";
            try {
                text = File.ReadAllText(path); 
            }
            catch
            {
                return "123.123";
            }
            string morse = "";
            foreach (char c in text)
            {
                switch (c)
                {
                    case '\u200c': morse += '-'; break;
                    case '\u200B': morse += '.'; break;
                    case '\u200D': morse += ' '; break;
                    case '\u2060': morse += "/"; break;
                    
                }
            }
            return MorseCode.ConvertMorseToEntry(morse);
        }
    }

}
