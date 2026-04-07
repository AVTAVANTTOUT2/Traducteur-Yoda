using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace JediTranslator
{
    public sealed class TraducteurJedi
    {
        private static readonly string[] SentenceDelimiters = { ".", "!", "?", ";" };

        public string Traduire(string texte)
        {
            if (string.IsNullOrWhiteSpace(texte))
            {
                return string.Empty;
            }

            string normalized = texte.Trim();

            if (ContainsDangerousForce(normalized))
            {
                throw new DarkForceDetectedException();
            }

            string[] fragments = Regex.Split(normalized, @"(?<=[.!?;])\s*");
            return string.Join(" ", fragments.Select(TransformerFragment)).Trim();
        }

        private static bool ContainsDangerousForce(string phrase)
        {
            return phrase.Contains("côté obscur", StringComparison.OrdinalIgnoreCase)
                || phrase.Contains("forces obscur", StringComparison.OrdinalIgnoreCase)
                || phrase.Contains("force obscur", StringComparison.OrdinalIgnoreCase)
                || phrase.Contains("Dark Force", StringComparison.OrdinalIgnoreCase);
        }

        private static string TransformerFragment(string fragment)
        {
            if (string.IsNullOrWhiteSpace(fragment))
            {
                return string.Empty;
            }

            char lastChar = fragment[^1];
            bool hasPunctuation = SentenceDelimiters.Contains(lastChar.ToString());

            string punctuation = hasPunctuation ? lastChar.ToString() : string.Empty;
            string content = hasPunctuation ? fragment[..^1].Trim() : fragment.Trim();

            if (string.IsNullOrWhiteSpace(content))
            {
                return punctuation;
            }

            string translatedContent = Reordonner(content);
            return hasPunctuation ? translatedContent + punctuation : translatedContent;
        }

        private static string Reordonner(string phrase)
        {
            if (phrase.Contains(','))
            {
                return ReordonnerParVirgule(phrase);
            }

            string[] words = phrase.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            return words.Length switch
            {
                < 4 => phrase,
                >= 5 => $"{string.Join(" ", words[^2..])}, {string.Join(" ", words[..^2])}",
                _ => $"{string.Join(" ", words[^2..])}, {string.Join(" ", words[..^2])}"
            };
        }

        private static string ReordonnerParVirgule(string phrase)
        {
            int index = phrase.IndexOf(',', StringComparison.Ordinal);
            if (index < 0)
            {
                return phrase;
            }

            string left = phrase[..index].Trim();
            string right = phrase[(index + 1)..].Trim();

            return string.IsNullOrEmpty(right) ? left : $"{right} {left}";
        }
    }

    public sealed class DarkForceDetectedException : Exception
    {
        public DarkForceDetectedException()
            : base("Force obscur détectée : abandonnez immédiatement.")
        {
        }
    }
}
