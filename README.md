# LotinKrill

O'zbek tili uchun lotin ↔ kirill transliteratori, yangi alifbo (`Ö`, `Ğ`, `Ş`, `Ç`) bilan. Tashqi bog'liqliklarsiz.

Qo'llab-quvvatlanadi: .NET 6, 7, 8, 9, 10 va .NET Standard 2.0 (.NET Framework 4.6.1+).

```bash
dotnet add package LotinKrill
```

```csharp
using LotinKrill;

Transliterator.ToCyrillic("Qo'qon shahri, Navro‘z ko‘chasi 108-uy");
// Қўқон шаҳри, Наврўз кўчаси 108-уй

Transliterator.ToCyrillic("Tuman administratsiyasi");   // Туман администрацияси
Transliterator.ToCyrillic("SHOKIROVA GULNORA");         // ШОКИРОВА ГУЛНОРА

Transliterator.ToLatin("Ўзбекистон Республикаси");      // Oʻzbekiston Respublikasi
```

`null` berilsa `null` qaytadi. Kirill harflari, raqamlar va tinish belgilari o'zgarishsiz qoladi, shuning uchun aralash matnni ham to'g'ridan-to'g'ri uzatish mumkin.

## Lotin → kirill qoidalari

- **Apostroflar** — `'` `` ` `` `ʹ` `ʻ` `ʼ` `ʽ` `ˊ` `ˋ` `‘` `’` bir xil ishlanadi:
  - `o'` → `ў`, `g'` → `ғ` (so'z oxirida ham: `tog'` → `тоғ`)
  - so'z ichida → `ъ` (`ma'lumot` → `маълумот`)
  - `s'h` → `сҳ` (`Is'hoq` → `Исҳоқ`)
  - so'z chegarasida — qo'shtirnoq, o'zgarishsiz (`‘Mirzo’` → `‘Мирзо’`)
- `e` → `э` so'z boshida va unlidan keyin, aks holda `е`; `ye`/`yo`/`yu`/`ya` → `е`/`ё`/`ю`/`я`.
  - Istisno — ruscha familiya va otasining ismi qo'shimchasi: so'z oxiridagi `-ev`, `-eva`, `-evich`, `-evna` da unlidan keyin ham `е` (`Fayzullaev` → `Файзуллаев`, `Abdullaevich` → `Абдуллаевич`, `Matveeva` → `Матвеева`).
- **Istisno lug'ati** (~1080 o'zlashma so'z): `ц` (`administratsiya` → `администрация`), `ь` (`oktabr` → `октябрь`), `э` (`karate` → `каратэ`), `йо`/`йу`/`йа` (`rayon` → `район`), `сҳ` (`mushaf` → `мусҳаф`).
  - O'zbekcha qo'shimchalar bilan ishlaydi: `administratsiyasining`, `militsiyaga`, `dezinfeksiyalashtirilgan`.
  - Qo'shimcha oldidan `ь` tushadi: `1 oktabrdan` → `1 октябрдан`, `roli` → `роли`.
  - O'zak faqat to'liq so'zga yoki qo'shimchalar zanjiriga mos keladi, shuning uchun o'zbekcha so'zlar buzilmaydi: `sirka` → `сирка` (`цирк` emas), `mergan` → `мерган` (`мэр` emas).
- **KATTA harfli matn** to'liq katta harfda chiqadi: `YO‘LDOSHEV` → `ЙЎЛДОШЕВ`.
- **Raqamga yopishgan lotin harflari** kod hisoblanadi va o'zgarmaydi: `01A123BC`, `v1`, `12A`.

## Kirill → lotin qoidalari

- `ц` → `s` so'z boshida va undoshdan keyin, `ts` unlidan keyin (`цирк` → `sirk`, `федерация` → `federatsiya`).
- `е` → `ye` so'z boshida, unlidan va `ъ`/`ь` dan keyin (`Европа` → `Yevropa`, `съезд` → `syezd`).
- `ў`/`ғ` → `oʻ`/`gʻ` (U+02BB), `ъ` → `ʼ` (U+02BC), `ь` tushadi.
- `Сентябрь`/`Октябрь` → `Sentabr`/`Oktabr`.

## Yangi alifbo (O'RQ-1184)

2026-yil 21-oktabrda imzolangan, 2027-yil 22-apreldan kuchga kiradigan qonun bo'yicha `O'`, `G'`, `Sh`, `Ch` o'rniga `Ö`, `Ğ`, `Ş`, `Ç` harflari kiritildi, `Ng` alifbodan chiqarildi (so'zlarda o'zgarmaydi: `tong`). Eski yozuvdagi hujjatlar kuchida qoladi, shuning uchun `ToLatin`/`ToCyrillic` eski yozuv bilan ishlashda davom etadi.

```csharp
Transliterator.ToLatinNew("Ўзбекистон, Тошкент шаҳри");        // Özbekiston, Toşkent şahri
Transliterator.LatinToNew("O‘zbekiston, Toshkent shahri");      // Özbekiston, Toşkent şahri
Transliterator.ToCyrillicFromNew("Özbekiston, Toşkent şahri");  // Ўзбекистон, Тошкент шаҳри
```

- Harflar qonun matnidagi belgilar bilan: `Ö ö` (U+00D6/U+00F6), `Ğ ğ` (U+011E/U+011F), `Ş ş` (U+015E/U+015F, cedilla), `Ç ç` (U+00C7/U+00E7), tutuq — `ʼ` (U+02BC).
- **`ToLatinNew`** — kirill → yangi lotin. `ц`/`е`/`ъ`/`ь` qoidalari `ToLatin` bilan bir xil (`мўъжиза` → `möʼjiza`). Yangi alifboda `sh` faqat s va h bo'la oladi: `Исҳоқ` → `Ishoq`.
- **`LatinToNew`** — eski lotin → yangi lotin. Faqat `o'`, `g'`, `sh`, `ch` almashadi, tutuq va boshqa apostroflar o'zgarishsiz qoladi: `a'lochi` → `a'loçi`, `Is'hoq` → `Is'hoq`. Lug'atdagi `сҳ` so'zlari `ş` ga aylanmaydi (`mushaf`, `ashob`). Raqamga yopishgan kodlar o'zgarmaydi.
- **`ToCyrillicFromNew`** — yangi lotin → kirill. Istisno lug'ati va qo'shimchalar yangi alifboda ham ishlaydi (`administratsiyasining`, `vulgarlaştirmoq`). `sh` → `сҳ` (`Ishoq` → `Исҳоқ`). Eski yozuvdagi `o'`, `g'`, `ch` ham tushuniladi, `sh` esa yo'q — eski matn uchun `ToCyrillic` dan foydalaning.
- Kirish matnida tutuq belgisi bo'lmasa, natijada ham bo'lmaydi: `moʻjiza` → `möjiza`.

## Cheklovlar

- Lotin yozuvi kirillga nisbatan kam ma'lumot saqlaydi. Lug'atda yo'q o'zlashma so'zlar harfma-harf o'giriladi: `Tsoy` → `Тсой`, `obyekt` → `обект`.
- `c` va `w` harflari o'zbek alifbosida yo'q, ular o'zgarishsiz qoladi.
- Manbadagi imlo xatolari tuzatilmaydi (`xokimiyati` → `хокимияти`).
- `"` apostrof sifatida qabul qilinmaydi (`Ulug"bek`).
- Qisqartmalar oddiy so'z kabi o'giriladi (`PDF` → `ПДФ`).

## Manba

Istisno lug'atlari va asosiy qoidalar Anvar'ning [`transliterate.py`](https://github.com/anvarnarz/telegram-analysis/blob/6cc6b7ed02f0774b362bca2377e49b7531c3338f/transliterate.py) faylidan olingan (asl repoda litsenziya ko'rsatilmagan). C# kodi yangidan yozilgan va Python versiyadagi quyidagi kamchiliklar tuzatilgan:

- faqat `ʻ`/`‘` apostroflari tanilardi;
- lug'at o'zaklari so'z boshiga mos kelib, o'zbekcha so'zlarni buzardi (`tushuntirish` → `тушьунтириш`);
- istisnolar so'z matn boshida bo'lmasa buzilardi (`Tuman administratsiyasi` → `Туман администратсияцси`);
- istisnolar faqat kichik harfli so'zlarda ishlardi;
- bir so'zdagi ikkinchi `ts` almashtirilmasdi (`assotsiatsiya` → `ассоциатсия`);
- `йо`/`йу`/`йа`/`йе`/`сҳ` lug'atlari ishlatilmasdi (`rayon` → `раён`);
- KATTA harfli matn lotinga `ShOKIROVA` ko'rinishida chiqardi;
- har bir chaqiruvda ~1100 ta regex o'tishi — C# versiya bir o'tishda ishlaydi (~2000 marta tez).

Lug'atdan o'zbekcha so'z bilan bir xil yoziladigan `kon`, `sol`, `tol`, `tush`, `polka`, `yod`, `yodlamoq` chiqarib tashlangan.

## Litsenziya

[MIT](LICENSE)
