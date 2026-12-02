namespace LotinKrill.Tests;

// Yangi alifbo (O'RQ-1184): Ö, Ğ, Ş, Ç
public class NewAlphabetTests
{
    [Theory]
    [InlineData("Ўзбекистон Республикаси", "Özbekiston Respublikasi")]
    [InlineData("ЎЗБЕКИСТОН", "ÖZBEKISTON")]
    [InlineData("Тошкент шаҳри", "Toşkent şahri")]
    [InlineData("ШОКИРОВА ГУЛНОРА", "ŞOKIROVA GULNORA")]
    [InlineData("Чилонзор", "Çilonzor")]
    [InlineData("Ғафур Ғулом", "Ğafur Ğulom")]
    [InlineData("тоғ", "toğ")]
    [InlineData("Йўлдошев", "Yöldoşev")]
    [InlineData("маъно", "maʼno")]
    [InlineData("мўъжиза", "möʼjiza")]
    [InlineData("Исҳоқ", "Ishoq")]                 // yangi alifboda sh — s va h
    [InlineData("тонг", "tong")]                   // ng o'zgarmaydi
    [InlineData("федерация", "federatsiya")]
    [InlineData("Европа", "Yevropa")]
    [InlineData("1 Октябрь", "1 Oktabr")]
    public void ToLatinNew(string cyrillic, string expected) =>
        Assert.Equal(expected, Transliterator.ToLatinNew(cyrillic));

    [Fact]
    public void ToLatinNew_UsesCodePointsFromLaw()
    {
        Assert.Equal("Öö", Transliterator.ToLatinNew("Ўў"));
        Assert.Equal("Ğğ", Transliterator.ToLatinNew("Ғғ"));
        Assert.Equal("Şş", Transliterator.ToLatinNew("Шш")); // cedilla, Ș (U+0218) emas
        Assert.Equal("Çç", Transliterator.ToLatinNew("Чч"));
    }

    [Theory]
    [MemberData(nameof(ToCyrillicTests.Apostrophes), MemberType = typeof(ToCyrillicTests))]
    public void LatinToNew_AllApostrophes(string a)
    {
        Assert.Equal("Qöqon", Transliterator.LatinToNew($"Qo{a}qon"));
        Assert.Equal("toğ", Transliterator.LatinToNew($"tog{a}"));
        Assert.Equal("ÖĞLI", Transliterator.LatinToNew($"O{a}G{a}LI"));
        Assert.Equal("Yöldoşev", Transliterator.LatinToNew($"Yo{a}ldoshev"));
        Assert.Equal($"ma{a}lumot", Transliterator.LatinToNew($"ma{a}lumot")); // tutuq o'zgarmaydi
    }

    [Theory]
    [InlineData("a'lochi", "a'loçi")]
    [InlineData("is'hoq", "is'hoq")]               // apostrof o'zgarishsiz
    [InlineData("mas’uliyat, ishonch", "mas’uliyat, işonç")]
    [InlineData("IMAN’ga", "IMAN’ga")]
    [InlineData("‘Mirzo’", "‘Mirzo’")]             // qo'shtirnoq
    [InlineData("SHOKIROVA", "ŞOKIROVA")]
    [InlineData("Shahar, CHILONZOR", "Şahar, ÇILONZOR")]
    [InlineData("tong, ming", "tong, ming")]
    [InlineData("mushaf, ashoblari", "mushaf, ashoblari")] // сҳ istisnolari
    [InlineData("01SH123", "01SH123")]             // kod
    [InlineData("Ўзбекистон", "Ўзбекистон")]
    public void LatinToNew(string latin, string expected) =>
        Assert.Equal(expected, Transliterator.LatinToNew(latin));

    [Fact]
    public void LatinToNew_RealText() =>
        Assert.Equal(
            "Özbekistonda Islom moliyasi rivojlanişini xohlaymiz. Lekin şu yölda birinçi bölib " +
            "tavakkal qilgan loyihalarga osonlikça bosim berib qöyamiz. Man şaxsan IMAN’ga " +
            "investitsiya qilmaganman. Hisob-kitoblarini töğrilab olişsin.",
            Transliterator.LatinToNew(
                "O‘zbekistonda Islom moliyasi rivojlanishini xohlaymiz. Lekin shu yo‘lda birinchi bo‘lib " +
                "tavakkal qilgan loyihalarga osonlikcha bosim berib qo‘yamiz. Man shaxsan IMAN’ga " +
                "investitsiya qilmaganman. Hisob-kitoblarini to‘g‘rilab olishsin."));

    [Theory]
    [InlineData("Özbekiston Respublikasi", "Ўзбекистон Республикаси")]
    [InlineData("ÖZBEKISTON", "ЎЗБЕКИСТОН")]
    [InlineData("Toşkent şahri", "Тошкент шаҳри")]
    [InlineData("ŞOKIROVA GULNORA", "ШОКИРОВА ГУЛНОРА")]
    [InlineData("Yöldoşev", "Йўлдошев")]
    [InlineData("toğ", "тоғ")]
    [InlineData("möʼjiza", "мўъжиза")]
    [InlineData("Ishoq", "Исҳоқ")]
    [InlineData("ISHOQ", "ИСҲОҚ")]
    [InlineData("is'hoq", "исҳоқ")]                // LatinToNew apostrofni saqlaydi
    [InlineData("a'loçi", "аълочи")]
    [InlineData("o'zbek, çoy", "ўзбек, чой")]      // eski o' ham tushuniladi
    [InlineData("Xoltöraevich", "Холтўраевич")]
    [InlineData("Fayzullaev", "Файзуллаев")]
    [InlineData("aeroport", "аэропорт")]
    [InlineData("01A123BC", "01A123BC")]
    public void ToCyrillicFromNew(string latin, string expected) =>
        Assert.Equal(expected, Transliterator.ToCyrillicFromNew(latin));

    // Istisno lug'ati kalitlari eski yozuvda — yangi alifboda ham topilishi kerak
    [Theory]
    [InlineData("administratsiyasining", "администрациясининг")]
    [InlineData("vulgarlaştirmoq", "вульгарлаштирмоқ")]
    [InlineData("obrö-eʼtiborli", "обрў-эътиборли")]
    [InlineData("1 oktabrdan", "1 октябрдан")]
    [InlineData("rayon", "район")]
    [InlineData("mushaf", "мусҳаф")]
    [InlineData("sirka", "сирка")]
    public void ToCyrillicFromNew_ExceptionWords(string latin, string expected) =>
        Assert.Equal(expected, Transliterator.ToCyrillicFromNew(latin));

    [Theory]
    [InlineData("Ўзбекистон Республикаси")]
    [InlineData("Тошкент шаҳри, Чилонзор тумани")]
    [InlineData("ШОКИРОВА ГУЛНОРА")]
    [InlineData("Йўлдошев Ғафур")]
    [InlineData("мўъжиза")]
    [InlineData("Исҳоқ")]
    [InlineData("маълумот")]
    [InlineData("администрацияси")]
    [InlineData("1 октябрдан")]
    public void RoundTrip(string cyrillic) =>
        Assert.Equal(cyrillic, Transliterator.ToCyrillicFromNew(Transliterator.ToLatinNew(cyrillic)));

    // Kirill → eski lotin → yangi lotin == kirill → yangi lotin
    [Theory]
    [InlineData("Ўзбекистон Республикаси")]
    [InlineData("Тошкент шаҳри, Чилонзор тумани")]
    [InlineData("ШОКИРОВА ГУЛНОРА")]
    [InlineData("Йўлдошев Ғафур")]
    [InlineData("тоғ")]
    [InlineData("маълумот")]
    public void LatinToNew_MatchesToLatinNew(string cyrillic) =>
        Assert.Equal(Transliterator.ToLatinNew(cyrillic), Transliterator.LatinToNew(Transliterator.ToLatin(cyrillic)));

    [Fact]
    public void NullAndEmpty()
    {
        Assert.Null(Transliterator.ToLatinNew(null));
        Assert.Null(Transliterator.LatinToNew(null));
        Assert.Null(Transliterator.ToCyrillicFromNew(null));
        Assert.Equal("", Transliterator.ToLatinNew(""));
        Assert.Equal("", Transliterator.LatinToNew(""));
        Assert.Equal("", Transliterator.ToCyrillicFromNew(""));
    }
}
