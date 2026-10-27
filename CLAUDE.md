# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this is

`LotinKrill` is a dependency-free NuGet library for Uzbek Latin ↔ Cyrillic transliteration. The public surface is the static `Transliterator` class: `ToCyrillic` / `ToLatin` for the current (old) Latin script, and `ToLatinNew` / `LatinToNew` / `ToCyrillicFromNew` for the new alphabet from law O'RQ-1184 (Ö Ğ Ş Ç replace O' G' Sh Ch; in force from 2027-04-22). The old methods' output must not change. README, CHANGELOG, XML docs, code comments and commit messages are written in Uzbek (Latin script); keep new ones in Uzbek too.

## Commands

```bash
dotnet build                                   # builds all 6 library TFMs + tests
dotnet test                                    # runs tests on net9.0 AND net10.0 (both runtimes needed)
dotnet test -f net10.0                         # one TFM only
dotnet test -f net10.0 --filter "FullyQualifiedName~ToCyrillicTests.LetterRules"   # single test
dotnet pack src/LotinKrill -c Release -o artifacts   # .nupkg + .snupkg (artifacts/ is gitignored)
```

## Build constraints

- The library targets `netstandard2.0;net6.0;…;net10.0`. Code must compile on **netstandard2.0**: no span-based or newer BCL overloads (e.g. use `IndexOf('-') >= 0`, `Substring`, not `Contains(char)` / ranges). Missing attributes go in `Polyfills.cs` under `#if NETSTANDARD2_0`.
- `TreatWarningsAsErrors`, `Nullable` enabled, `ImplicitUsings` **disabled** — global usings live in `src/LotinKrill/Usings.cs` and `tests/LotinKrill.Tests/Usings.cs`. `GenerateDocumentationFile` is on, so public members need XML docs.
- Central package management: versions go in `Directory.Packages.props`, `PackageReference` items carry no `Version`. `nuget.config` restricts sources to nuget.org. The library itself must stay free of package dependencies.
- Shared package metadata/SourceLink is in `Directory.Build.props`; the package `<Version>` is in `src/LotinKrill/LotinKrill.csproj`. A release bumps that version and adds a CHANGELOG entry (Keep a Changelog format).
- Tests target only net9.0/net10.0 (xunit.runner.visualstudio 3.x doesn't support net6/7).
- `README.md` is packed as the NuGet readme and documents every transliteration rule and limitation — update it when behavior changes.

## Architecture

Both directions are hand-written single-pass scanners over a `StringBuilder` (no regex — a deliberate improvement over the original Python `transliterate.py`). Characters outside the source script pass through unchanged, so mixed text is safe.

**Latin → Cyrillic** (`LatinToCyrillic.cs`) is the complex direction:
1. `Convert` splits text into words via `ScanWord`: Latin letters plus internal apostrophes/hyphens. A trailing apostrophe belongs to the word only after `g` (`tog'`); otherwise it's a quote mark. Words touching a digit are treated as codes (`01A123BC`, `v1`) and left as-is.
2. `AppendWord` detects ALL-CAPS (>1 letter, no lowercase → whole output uppercase). Hyphenated words are first tried whole against the dictionary, then per hyphen segment.
3. `TryAppendException` normalizes the word (ASCII-lowercase, all apostrophes → `'`) and looks for the **longest prefix** in `ExceptionWords.LatinToCyrillic`. A prefix match is accepted only if the remainder is a valid Uzbek suffix chain (`Suffixes.IsChain`). A trailing `ь` in the dictionary value is dropped when a suffix follows (`oktabr` → `октябрь`, `oktabrdan` → `октябрдан`). The suffix remainder then goes through the normal letter rules.
4. `AppendByRules` handles letter rules: `o'`→`ў`, `g'`→`ғ`, `sh`/`ch`, `yo`/`yu`/`ya`/`ye`, `e`→`э` at word start or after a vowel (including `o'`), `s'h`→`сҳ`, other in-word apostrophes →`ъ`. `c`/`w` pass through.

`Suffixes.cs` is a small recursive grammar (nominal suffixes → verbalizers → voice suffixes → verb endings → nominal again). It is what stops dictionary stems from corrupting native words (`sirka` must not become `цирк…`, `mergan` not `мэр…`). Adding dictionary entries or suffixes can introduce such false matches — `ExceptionWords_DoNotMatchNativeWords` in `ToCyrillicTests.cs` guards this.

`ExceptionWords.cs` (~1080 entries, from Anvar's `transliterate.py`): keys are lowercase with apostrophes normalized to `'`, values are lowercase Cyrillic (casing is applied at runtime). Words spelled identically to a native Uzbek word (`kon`, `sol`, `tol`, `tush`, `polka`, `yod`, `yodlamoq`) were intentionally removed — don't re-add homographs. `MaxKeyLength` is computed from the keys.

**Cyrillic → Latin** (`CyrillicToLatin.cs`) needs no dictionary: per-letter mapping with context rules for `ц` (`s` vs `ts`), `е` (`ye` vs `e`), `ъ` (dropped before `е/ё/ю/я`, else `ʼ`), and `я` in `Сентябрь`/`Октябрь`. Output uses U+02BB (`ʻ`) in `oʻ`/`gʻ` and U+02BC (`ʼ`) for the tutuq belgisi. Letters outside the Uzbek alphabet (`щ`, `ы`) pass through.

**New alphabet.** Both converters take a `newAlphabet` flag rather than having separate copies. Cyrillic → new Latin only swaps four mappings. For new Latin → Cyrillic, `NormalizeNewKey` rewrites the word into an old-script dictionary key (ş→`sh`, ö→`o'`, and a real s+h→`s'h`) and keeps a `keyStart` map back to word positions, so the dictionary and `Suffixes` work unchanged. In the new alphabet `sh` means с+ҳ, but old `o'`/`g'`/`ch` are still accepted leniently. `LatinToNewLatin.cs` (old → new) changes only `o'`/`g'`/`sh`/`ch`, leaves every apostrophe as-is, and uses `ExceptionWords.FindStem` to keep `sh` in сҳ stems (`mushaf`, `ashob`).

`Chars.cs` holds shared character classification. The 10 accepted apostrophe variants are listed in three places that must stay in sync: `Chars.IsApostrophe`, the `Apostrophes` theory data in `ToCyrillicTests.cs`, and the README.

## Tests

xUnit `[Theory]` + `[InlineData]`, grouped by rule. When a case fixes a bug inherited from the Python original, the convention is a trailing comment with the Python output (e.g. `// Python: ShOKIROVA`).
