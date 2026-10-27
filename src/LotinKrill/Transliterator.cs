namespace LotinKrill
{
    /// <summary>O'zbek tili uchun lotin ↔ kirill transliteratori.</summary>
    public static class Transliterator
    {
        /// <summary>
        /// Lotin yozuvidagi o'zbekcha matnni kirillga o'giradi.
        /// Kirill harflari, raqamlar va boshqa belgilar o'zgarishsiz qoladi,
        /// shuning uchun aralash matnni ham xavfsiz uzatish mumkin.
        /// </summary>
        /// <param name="text">Lotin (yoki aralash) matn.</param>
        /// <returns>Kirill matn; <paramref name="text"/> <c>null</c> bo'lsa — <c>null</c>.</returns>
        [return: NotNullIfNotNull(nameof(text))]
        public static string? ToCyrillic(string? text)
        {
            if (text is null || text.Length == 0) return text;
            return LatinToCyrillic.Convert(text, newAlphabet: false);
        }

        /// <summary>
        /// Kirill yozuvidagi o'zbekcha matnni lotinga o'giradi (o‘/g‘ uchun ʻ, tutuq uchun ʼ).
        /// Lotin harflari, raqamlar va boshqa belgilar o'zgarishsiz qoladi.
        /// </summary>
        /// <param name="text">Kirill (yoki aralash) matn.</param>
        /// <returns>Lotin matn; <paramref name="text"/> <c>null</c> bo'lsa — <c>null</c>.</returns>
        [return: NotNullIfNotNull(nameof(text))]
        public static string? ToLatin(string? text)
        {
            if (text is null || text.Length == 0) return text;
            return CyrillicToLatin.Convert(text, newAlphabet: false);
        }

        /// <summary>
        /// Kirill yozuvidagi o'zbekcha matnni yangi lotin alifbosiga o'giradi
        /// (O'RQ-1184, 2027-yil 22-apreldan): ў → ö, ғ → ğ, ш → ş, ч → ç, tutuq uchun ʼ.
        /// Lotin harflari, raqamlar va boshqa belgilar o'zgarishsiz qoladi.
        /// </summary>
        /// <param name="text">Kirill (yoki aralash) matn.</param>
        /// <returns>Yangi alifbodagi lotin matn; <paramref name="text"/> <c>null</c> bo'lsa — <c>null</c>.</returns>
        [return: NotNullIfNotNull(nameof(text))]
        public static string? ToLatinNew(string? text)
        {
            if (text is null || text.Length == 0) return text;
            return CyrillicToLatin.Convert(text, newAlphabet: true);
        }

        /// <summary>
        /// Eski lotin yozuvidagi matnni yangi alifboga o'giradi: o' → ö, g' → ğ, sh → ş, ch → ç.
        /// Tutuq belgisi va boshqa apostroflar (s'h dagi ham) o'zgarishsiz qoladi.
        /// Kirill harflari, raqamlar va raqamga yopishgan kodlar o'zgarmaydi.
        /// </summary>
        /// <param name="text">Eski lotin (yoki aralash) matn.</param>
        /// <returns>Yangi alifbodagi matn; <paramref name="text"/> <c>null</c> bo'lsa — <c>null</c>.</returns>
        [return: NotNullIfNotNull(nameof(text))]
        public static string? LatinToNew(string? text)
        {
            if (text is null || text.Length == 0) return text;
            return LatinToNewLatin.Convert(text);
        }

        /// <summary>
        /// Yangi lotin alifbosidagi matnni kirillga o'giradi. Yangi alifboda sh — s va h
        /// (Ishoq → Исҳоқ); eski yozuvdagi o', g', ch ham tushuniladi.
        /// Kirill harflari, raqamlar va boshqa belgilar o'zgarishsiz qoladi.
        /// </summary>
        /// <param name="text">Yangi lotin (yoki aralash) matn.</param>
        /// <returns>Kirill matn; <paramref name="text"/> <c>null</c> bo'lsa — <c>null</c>.</returns>
        [return: NotNullIfNotNull(nameof(text))]
        public static string? ToCyrillicFromNew(string? text)
        {
            if (text is null || text.Length == 0) return text;
            return LatinToCyrillic.Convert(text, newAlphabet: true);
        }
    }
}
