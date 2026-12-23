///ETML 
///Auteur : Hugo Schweizer 
///Date : 16.12.2026 
///Description : Programme qui permet de cacher du texte dans un texte et de trouver du texte cacher dans un fichier.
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

        /// <summary>
        /// Affiche le menu de steganographie
        /// </summary>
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
                    Console.WriteLine("Le texte avec stéganographie a été sauvegardé dans le fichier Documents/stegano.txt ");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Une erreure à survenue lord de la stéganographie, sois vous y avez mis un caractère non pris en charge sois un problème de notre côté.");
                    Console.ResetColor();
                    Console.ReadKey();
                }
                Console.ReadKey();
            }
            else if (choice == "2")
            {
                //Permet de récupérer le chemin d'accès local de Documents
                string path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                Console.WriteLine($"Nous cherchons dans {path} le fichier \"stegano.txt\"");
                string réponse = Decode();
                if (réponse == "123.123") //Affiche une erruer.
                {
                    Console.ForegroundColor= ConsoleColor.Red;
                    Console.WriteLine($"Il n'y a pas de fichier dans {path}");
                    Console.ResetColor();   
                }
                else
                {
                    Console.WriteLine($"Voici le text caché décodé : {réponse}");
                }
                Console.ReadKey();
            }



        }


        /// <summary>
        /// Cache du texte invisible dans un texte visible.
        /// </summary>
        /// <param name="visibleText">Texte qui sera affiché</param>
        /// <param name="hideText">texte qui sera invisible et caché.</param>
        /// <returns>Un bool de si l'encodage à fonctionné ou non.</returns>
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

            int position = visibleText.Length /2; //Donne la position qui est la moitié du texte.

            answer = visibleText;
            answer = answer.Insert(position, hideTextMorse); //Insert le texte caché à la moitié du texte visible.

            //Permet de récupérer le chemin d'accès local de Documents
            string path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            File.WriteAllText(path + "\\stegano.txt", answer); //Écrit et écrase le texte.
            return true;
        }

        /// <summary>
        /// Trouve du texte caché dans un texte et l'affiche.
        /// </summary>
        /// <param name="path">le chemin du fichier avec le texte caché</param>
        /// <returns>Un string du texte caché.</returns>
        static string Decode()
        {
            //Permet de récupérer le chemin d'accès local de Documents
            string path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "\\stegano.txt";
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
