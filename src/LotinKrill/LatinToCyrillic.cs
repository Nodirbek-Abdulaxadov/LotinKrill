namespace LotinKrill
{
    internal static class LatinToCyrillic
    {
        /// <param name="text">Lotin (yoki aralash) matn.</param>
        /// <param name="newAlphabet">
        /// Yangi alifbo (O'RQ-1184): ö, ğ, ş, ç harflari, sh esa s va h (Ishoq → Исҳоқ).
        /// Eski yozuvdagi o', g', ch ham tushuniladi.
        /// </param>
        internal static string Convert(string text, bool newAlphabet)
        {
            var sb = new StringBuilder(text.Length);
            var i = 0;
            while (i < text.Length)
            {
                if (!IsLetter(text[i], newAlphabet))
                {
                    sb.Append(text[i]);
                    i++;
                    continue;
                }
                var end = ScanWord(text, i, newAlphabet);
                // Raqamga yopishgan lotin harflari — kod (01A123BC, v1, 12A): o'zgarishsiz
                if ((i > 0 && char.IsDigit(text[i - 1])) || (end < text.Length && char.IsDigit(text[end])))
                    sb.Append(text, i, end - i);
                else
                    AppendWord(sb, text.Substring(i, end - i), newAlphabet);
                i = end;
            }
            return sb.ToString();
        }

        /// <summary>
        /// So'z: lotin harflari + so'z ichidagi apostrof va defis.
        /// So'z oxiridagi apostrof faqat g' (tog', bog') uchun so'zga qo'shiladi —
        /// boshqa holatda u qo'shtirnoq hisoblanadi (‘Mirzo’).
        /// </summary>
        internal static int ScanWord(string text, int start, bool newAlphabet)
        {
            var j = start + 1;
            while (j < text.Length)
            {
                var c = text[j];
                if (IsLetter(c, newAlphabet))
                {
                    j++;
                    continue;
                }
                var previousIsLetter = IsLetter(text[j - 1], newAlphabet);
                var nextIsLetter = IsLetterAt(text, j + 1, newAlphabet);
                if (Chars.IsApostrophe(c) && previousIsLetter &&
                    (nextIsLetter || Chars.ToLowerAscii(text[j - 1]) == 'g'))
                {
                    j++;
                    continue;
                }
                if (c == '-' && previousIsLetter && nextIsLetter)
                {
                    j++;
                    continue;
                }
                break;
            }
            return j;
        }

        private static void AppendWord(StringBuilder sb, string word, bool newAlphabet)
        {
            var allCaps = IsAllCaps(word);
            // Defisli istisnolar butun so'z bo'yicha: vitse-prezident, gastrol-konsert
            if (word.IndexOf('-') >= 0 && TryAppendException(sb, word, allCaps, newAlphabet)) return;

            var segmentStart = 0;
            for (var i = 0; i <= word.Length; i++)
            {
                if (i < word.Length && word[i] != '-') continue;
                var segment = word.Substring(segmentStart, i - segmentStart);
                if (!TryAppendException(sb, segment, allCaps, newAlphabet))
                    AppendByRules(sb, segment, 0, allCaps, newAlphabet);
                if (i < word.Length) sb.Append('-');
                segmentStart = i + 1;
            }
        }

        private static bool IsAllCaps(string word)
        {
            var letters = 0;
            foreach (var c in word)
            {
                if (!Chars.IsLatinLetter(c) && !Chars.IsNewLetter(c)) continue;
                if (char.IsLower(c)) return false;
                letters++;
            }
            return letters > 1;
        }

        /// <summary>Eng uzun istisno o'zagi + o'zbekcha qo'shimchalar zanjiri.</summary>
        private static bool TryAppendException(StringBuilder sb, string word, bool allCaps, bool newAlphabet)
        {
            int[]? keyStart = null;
            var key = newAlphabet ? NormalizeNewKey(word, out keyStart) : NormalizeKey(word);
            var value = ExceptionWords.FindStem(key, out var length);
            if (value is null) return false;
            // Qo'shimchalar so'zning qayeridan boshlanadi (yangi alifboda ş kalitda "sh" bo'ladi).
            // Hech bir qo'shimcha h yoki apostrofdan boshlanmaydi, shuning uchun o'zak ş/ö ni bo'lmaydi.
            var rest = keyStart is null ? length : Array.IndexOf(keyStart, length);
            if (rest < 0) return false;

            // ь qo'shimcha oldidan tushadi: rol → роль, roli → роли, oktabrdan → октябрдан
            if (length < key.Length && value[value.Length - 1] == 'ь')
                value = value.Substring(0, value.Length - 1);
            sb.Append(allCaps ? value.ToUpperInvariant()
                : char.IsUpper(word[0]) ? Chars.Capitalize(value)
                : value);
            AppendByRules(sb, word, rest, allCaps, newAlphabet);
            return true;
        }

        internal static string NormalizeKey(string word)
        {
            var chars = new char[word.Length];
            for (var i = 0; i < word.Length; i++)
                chars[i] = Chars.IsApostrophe(word[i]) ? '\'' : Chars.ToLowerAscii(word[i]);
            return new string(chars);
        }

        /// <summary>
        /// Yangi alifbodagi so'z kaliti eski yozuvda (ş → sh, ç → ch, ö → o', ğ → g', s+h → s'h),
        /// shuning uchun lug'at va qo'shimchalar ikkala alifboda bir xil ishlaydi.
        /// <paramref name="keyStart"/>[i] — so'zning i-belgisi kalitda qayerdan boshlanishi.
        /// </summary>
        private static string NormalizeNewKey(string word, out int[] keyStart)
        {
            var key = new StringBuilder(word.Length + 4);
            keyStart = new int[word.Length + 1];
            for (var i = 0; i < word.Length; i++)
            {
                keyStart[i] = key.Length;
                var c = word[i];
                if (Chars.IsApostrophe(c))
                {
                    key.Append('\'');
                    continue;
                }
                switch (char.ToLowerInvariant(c))
                {
                    case 'ş': key.Append("sh"); break;
                    case 'ç': key.Append("ch"); break;
                    case 'ö': key.Append("o'"); break;
                    case 'ğ': key.Append("g'"); break;
                    case 's' when i + 1 < word.Length && Chars.ToLowerAscii(word[i + 1]) == 'h':
                        key.Append("s'"); break;
                    default: key.Append(Chars.ToLowerAscii(c)); break;
                }
            }
            keyStart[word.Length] = key.Length;
            return key.ToString();
        }

        private static void AppendByRules(StringBuilder sb, string s, int start, bool allCaps, bool newAlphabet)
        {
            var i = start;
            while (i < s.Length)
            {
                var c = s[i];
                if (Chars.IsApostrophe(c))
                {
                    AppendApostrophe(sb, s, i, allCaps, newAlphabet);
                    i++;
                    continue;
                }
                if (!IsLetter(c, newAlphabet))
                {
                    sb.Append(c);
                    i++;
                    continue;
                }

                var lower = char.ToLowerInvariant(c);
                var next = i + 1 < s.Length ? Chars.ToLowerAscii(s[i + 1]) : '\0';
                var nextIsApostrophe = i + 1 < s.Length && Chars.IsApostrophe(s[i + 1]);
                char cyrillic;
                var consumed = 1;
                switch (lower)
                {
                    case 'o' when nextIsApostrophe && IsLetterAt(s, i + 2, newAlphabet):
                        cyrillic = 'ў'; consumed = 2; break;
                    case 'g' when nextIsApostrophe:
                        cyrillic = 'ғ'; consumed = 2; break;
                    // Yangi alifboda sh — s va h: Ishoq → Исҳоқ
                    case 's' when next == 'h' && !newAlphabet:
                        cyrillic = 'ш'; consumed = 2; break;
                    case 'c' when next == 'h':
                        cyrillic = 'ч'; consumed = 2; break;
                    // yo' → йў (Yo'ldosh), yo → ё
                    case 'y' when next == 'o' && !IsOApostrophe(s, i + 1, newAlphabet):
                        cyrillic = 'ё'; consumed = 2; break;
                    case 'y' when next == 'u':
                        cyrillic = 'ю'; consumed = 2; break;
                    case 'y' when next == 'a':
                        cyrillic = 'я'; consumed = 2; break;
                    case 'y' when next == 'e':
                        cyrillic = 'е'; consumed = 2; break;
                    // e → э so'z boshida va unlidan keyin, lekin ruscha familiya va
                    // otasining ismi qo'shimchasida е: Fayzullaev → Файзуллаев
                    case 'e':
                        cyrillic = i == 0 || (FollowsVowel(s, i) && !IsRussianNameSuffix(s, i + 1))
                            ? 'э' : 'е';
                        break;
                    default:
                        cyrillic = MapLetter(lower);
                        if (cyrillic == '\0')
                        {
                            sb.Append(c); // c, w — o'zbek alifbosida yo'q
                            i++;
                            continue;
                        }
                        break;
                }

                sb.Append(allCaps || char.IsUpper(c) ? char.ToUpperInvariant(cyrillic) : cyrillic);
                i += consumed;
            }
        }

        /// <summary>o'/g' ga tegishli bo'lmagan apostrof.</summary>
        private static void AppendApostrophe(StringBuilder sb, string s, int i, bool allCaps, bool newAlphabet)
        {
            var previousIsLetter = i > 0 && IsLetter(s[i - 1], newAlphabet);
            if (!previousIsLetter || !IsLetterAt(s, i + 1, newAlphabet))
            {
                sb.Append(s[i]);
                return;
            }
            // s'h — s va h ni ajratuvchi belgi: Is'hoq → Исҳоқ
            if (Chars.ToLowerAscii(s[i - 1]) == 's' && Chars.ToLowerAscii(s[i + 1]) == 'h') return;
            // tutuq belgisi: ma'lumot → маълумот, möʼjiza → мўъжиза
            sb.Append(allCaps ? 'Ъ' : 'ъ');
        }

        private static bool IsOApostrophe(string s, int i, bool newAlphabet) =>
            Chars.ToLowerAscii(s[i]) == 'o' && i + 1 < s.Length && Chars.IsApostrophe(s[i + 1]) &&
            IsLetterAt(s, i + 2, newAlphabet);

        private static bool FollowsVowel(string s, int i)
        {
            var previous = s[i - 1];
            if (Chars.IsLatinVowel(previous)) return true;
            // o' (ў) ham unli
            return Chars.IsApostrophe(previous) && i >= 2 && Chars.ToLowerAscii(s[i - 2]) == 'o';
        }

        /// <summary>
        /// e dan keyin so'z oxirigacha -v, -va, -vich, -vna qolgan:
        /// Fayzullaev, Matveeva, Abdullaevich, Kiev.
        /// </summary>
        private static bool IsRussianNameSuffix(string s, int start)
        {
            var length = s.Length - start;
            if (length < 1 || length > 4) return false;
            var tail = s.Substring(start).ToLowerInvariant();
            return tail is "v" or "va" or "vich" or "vna";
        }

        private static bool IsLetter(char c, bool newAlphabet) =>
            Chars.IsLatinLetter(c) || (newAlphabet && Chars.IsNewLetter(c));

        private static bool IsLetterAt(string s, int index, bool newAlphabet) =>
            index < s.Length && IsLetter(s[index], newAlphabet);

        private static char MapLetter(char lower) => lower switch
        {
            'a' => 'а', 'b' => 'б', 'd' => 'д', 'f' => 'ф', 'g' => 'г', 'h' => 'ҳ',
            'i' => 'и', 'j' => 'ж', 'k' => 'к', 'l' => 'л', 'm' => 'м', 'n' => 'н',
            'o' => 'о', 'p' => 'п', 'q' => 'қ', 'r' => 'р', 's' => 'с', 't' => 'т',
            'u' => 'у', 'v' => 'в', 'x' => 'х', 'y' => 'й', 'z' => 'з',
            // yangi alifbo
            'ö' => 'ў', 'ğ' => 'ғ', 'ş' => 'ш', 'ç' => 'ч',
            _ => '\0',
        };
    }
}
