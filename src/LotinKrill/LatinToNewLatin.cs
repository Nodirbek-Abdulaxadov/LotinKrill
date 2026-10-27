namespace LotinKrill
{
    /// <summary>
    /// Eski lotin yozuvi → yangi alifbo (O'RQ-1184): o' → ö, g' → ğ, sh → ş, ch → ç.
    /// Tutuq belgisi va boshqa apostroflar o'zgarishsiz qoladi (a'lochi → a'loçi, is'hoq → is'hoq).
    /// </summary>
    internal static class LatinToNewLatin
    {
        internal static string Convert(string text)
        {
            var sb = new StringBuilder(text.Length);
            var i = 0;
            while (i < text.Length)
            {
                if (!Chars.IsLatinLetter(text[i]))
                {
                    sb.Append(text[i]);
                    i++;
                    continue;
                }
                var end = LatinToCyrillic.ScanWord(text, i, newAlphabet: false);
                // Raqamga yopishgan lotin harflari — kod (01SH123): o'zgarishsiz
                if ((i > 0 && char.IsDigit(text[i - 1])) || (end < text.Length && char.IsDigit(text[end])))
                    sb.Append(text, i, end - i);
                else
                    AppendWord(sb, text, i, end);
                i = end;
            }
            return sb.ToString();
        }

        private static void AppendWord(StringBuilder sb, string text, int start, int end)
        {
            var segmentStart = start;
            for (var i = start; i <= end; i++)
            {
                if (i < end && text[i] != '-') continue;
                AppendSegment(sb, text.Substring(segmentStart, i - segmentStart));
                if (i < end) sb.Append('-');
                segmentStart = i + 1;
            }
        }

        private static void AppendSegment(StringBuilder sb, string s)
        {
            // сҳ li istisnolar (ashob, mushaf): o'zakdagi sh — s va h, ş emas
            var stem = ExceptionWords.FindStem(LatinToCyrillic.NormalizeKey(s), out var length);
            var separateShEnd = stem is not null && stem.Contains("сҳ") ? length : 0;
            for (var i = 0; i < s.Length; i++)
            {
                var letter = NewLetter(s, i, separateShEnd);
                if (letter == '\0')
                {
                    sb.Append(s[i]);
                    continue;
                }
                sb.Append(char.IsUpper(s[i]) ? char.ToUpperInvariant(letter) : letter);
                i++; // ikkinchi belgi (apostrof yoki h) yangi harfga kirdi
            }
        }

        private static char NewLetter(string s, int i, int separateShEnd)
        {
            if (i + 1 >= s.Length) return '\0';
            var next = s[i + 1];
            return Chars.ToLowerAscii(s[i]) switch
            {
                'o' when Chars.IsApostrophe(next) && Chars.IsLatinLetterAt(s, i + 2) => 'ö',
                'g' when Chars.IsApostrophe(next) => 'ğ',
                's' when Chars.ToLowerAscii(next) == 'h' && i >= separateShEnd => 'ş',
                'c' when Chars.ToLowerAscii(next) == 'h' => 'ç',
                _ => '\0',
            };
        }
    }
}
