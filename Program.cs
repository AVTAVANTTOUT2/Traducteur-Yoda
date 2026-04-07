using System;

namespace JediTranslator
{
    internal sealed class Program
    {
        private static void Main(string[] args)
        {
            string phrase = GetPhrase(args);
            if (string.IsNullOrWhiteSpace(phrase))
            {
                Console.WriteLine("Aucune phrase fournie. Le programme se termine.");
                return;
            }

            var translator = new TraducteurJedi();

            try
            {
                string translatedText = translator.Traduire(phrase);
                Console.WriteLine(translatedText);
            }
            catch (DarkForceDetectedException exception)
            {
                Console.WriteLine(exception.Message);
            }
        }

        private static string GetPhrase(string[] args)
        {
            if (args.Length > 0)
            {
                return string.Join(" ", args);
            }

            Console.Write("Entrez une phrase à traduire : ");
            return Console.ReadLine() ?? string.Empty;
        }
    }
}