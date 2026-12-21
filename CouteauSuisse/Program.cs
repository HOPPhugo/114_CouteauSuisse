///ETML 
///Auteur : Hugo Schweizer 
///Date : 11.11.2026 
///Description : Programme qui permet de gérer l'interface et les choix utilisateur, ce qui ensuite lance les différent programme disponible.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
namespace CouteauSuisse
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //L'état du sons si il est activé ou non.
            bool soundState = false;

            //Boucle du programme.
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.White;
                ShowMenu(soundState);
                ChooseOption(Console.ReadLine(), ref soundState);
            }
        }
        /// <summary>
        /// Affiche le menu pour choisir entre code morse, Convertion de base et steganographie.
        /// </summary>
        /// <param name="soundState">État du sons pour avoir ou non les bip du code morse.</param>
        static private  void ShowMenu(bool soundState)
        {
            Console.CursorVisible = false;
            Console.Clear();
            Console.SetCursorPosition(Console.WindowLeft/2, 0);
            Console.Write("Bienvenu dans le ");
            Console.ForegroundColor= ConsoleColor.Yellow;
            Console.Write("~~Couteau Suisse~~");
            Console.ResetColor();
            Console.WriteLine(" !\n");

            Console.Write("=== ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Couteau Suisse");
            Console.ResetColor();
            Console.Write(" - Utilitaires ===");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"\t [Son : {SoundStateString(soundState)}]");
            Console.ResetColor();
            Console.WriteLine("N° 1 : Convertire en code morse !");
            Console.WriteLine("N° 2 : Convertir des nombres entre différentes bases (Décimal <> Binaire <> Octal) et (Décimal <> Hexadécimal)");
            Console.WriteLine("N° 3 : Stéganographie");
            if (soundState)
            {
                Console.WriteLine("N° 4 : Désactiver le son.");
            }
            else
            {
                Console.WriteLine("N° 4 : Activer le son.");
            }
            Console.WriteLine("Autre ? : Quitter le ~~Couteau Suisse~~...\n");
            Console.CursorVisible=true;
        }

        /// <summary>
        /// Permet d'avoir un message personalisé selon l'état du son.
        /// </summary>
        /// <param name="soundState">L'état du son actuelle.</param>
        /// <returns>Un string "Activé" si true, sinon "Désactivé"</returns>
        static private string SoundStateString(bool soundState)
        {
            if (soundState)
            {
                return "Activé";
            }
            else
            {
                return "Désactivé";
            }
        }

        /// <summary>
        /// Permet de gérer le choix de l'utilisateur.
        /// </summary>
        /// <param name="userEntry">Le choix de l'utilisateur.</param>
        /// <param name="soundState">l'état du son</param>
        static private void ChooseOption(string userEntry, ref bool soundState)
        {
            switch (userEntry)
            {
                case "1": MorseCode.ShowMorseCode(MorseCode.ConvertIntoMorseCode(), soundState); break;
                case "2": ConvertBase.ShowMenu();break;
                case "3": Steganographie.ShowMenu(); break;
                case "4": soundState = !soundState; Console.Clear(); break;
                default: Validation(); break;
            }
        }

        /// <summary>
        /// Affiche une validation quand le user souhaite quitter l'app.
        /// </summary>
        static private void Validation()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Êtes vous sûre de vouloir quitter le programme ? (o/n) : \n");
            Console.ResetColor();
            if (Console.ReadLine()=="o")
            Environment.Exit(0);
            

        }
    }
}
