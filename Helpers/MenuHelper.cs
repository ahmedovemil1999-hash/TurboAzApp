using System;

namespace TurboAzApp.Helpers
{
    public static class MenuHelper
    {
        
        public static void ShowMainMenu()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("===========================================");
            Console.WriteLine("             TURBO.AZ KONSOL               ");
            Console.WriteLine("===========================================");
            Console.ResetColor();

            Console.WriteLine(" 1 -> Yeni elanlara bax");
            Console.WriteLine(" 2 -> Axtaris Et");
            Console.WriteLine(" 3 -> Avtomobil elani ver");
            Console.WriteLine(" 4 -> Elani Sil" );
            Console.WriteLine(" 0 -> Cixis Et");

            Console.WriteLine("-------------------------------------------");
            Console.Write("Seciminiz: ");
        }

       
        public static void ShowPostAdHeader()
        {
            Console.Clear();
            Console.BackgroundColor = ConsoleColor.DarkBlue;
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(" === YENİ ELAN YERLƏŞDİRMƏ PANELİ === ");
            Console.ResetColor();
            Console.WriteLine();
        }

        
    

        public static void PressAnyKey()
        {
            Console.WriteLine("\n-------------------------------------------");
            Console.WriteLine("Davam etmək üçün hər hansı bir düyməyə basın...");
            Console.ReadKey(true); 
        }

        public static void ShowHeader(string title)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("*******************************************");
            Console.WriteLine($"   {title.ToUpper()}   ");
            Console.WriteLine("*******************************************");
            Console.ResetColor();
            Console.WriteLine();
        }
    }
}
