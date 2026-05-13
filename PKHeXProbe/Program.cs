using PKHeX.Core;

const int BoxPreviewLimit = 20;

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: PKHeXProbe <path-to-save-file>");
    return 1;
}

var path = args[0];
if (!File.Exists(path))
{
    Console.Error.WriteLine($"Save file not found: {path}");
    return 1;
}

if (!SaveUtil.TryGetSaveFile(path, out var sav))
{
    Console.Error.WriteLine($"Unable to recognize save file: {path}");
    return 1;
}

PrintMetadata(path, sav);
return 0;

static void PrintMetadata(string path, SaveFile sav)
{
    var boxSlotsUsed = CountStoredPokemon(sav);

    Console.WriteLine($"File: {Path.GetFullPath(path)}");
    Console.WriteLine($"Type: {sav.GetType().Name}");
    Console.WriteLine($"Game: {sav.Version}");
    Console.WriteLine($"Generation: {sav.Generation}");
    Console.WriteLine($"Language: {FormatLanguage(sav.Language)}");
    Console.WriteLine($"Trainer: {sav.OT}");
    Console.WriteLine($"TID: {sav.DisplayTID.ToString(sav.TrainerIDDisplayFormat.GetTrainerIDFormatStringTID())}");
    Console.WriteLine($"SID: {sav.DisplaySID.ToString(sav.TrainerIDDisplayFormat.GetTrainerIDFormatStringSID())}");
    Console.WriteLine($"Gender: {FormatGender(sav.Gender)}");
    Console.WriteLine($"Money: {sav.Money}");
    Console.WriteLine($"Play Time: {sav.PlayTimeString}");
    Console.WriteLine($"Checksums Valid: {sav.ChecksumsValid}");
    Console.WriteLine($"Party Count: {(sav.HasParty ? sav.PartyCount : 0)}");
    Console.WriteLine($"Boxes: {(sav.HasBox ? sav.BoxCount : 0)}");
    Console.WriteLine($"Box Slots Used: {boxSlotsUsed}");

    PrintParty(sav);
    PrintBoxPreview(sav, BoxPreviewLimit);
}

static void PrintParty(SaveFile sav)
{
    Console.WriteLine();
    Console.WriteLine("Party:");

    if (!sav.HasParty || sav.PartyCount == 0)
    {
        Console.WriteLine("  (empty)");
        return;
    }

    for (int i = 0; i < sav.PartyCount; i++)
    {
        var pk = sav.GetPartySlotAtIndex(i);
        if (pk.Species == 0)
            continue;

        Console.WriteLine($"  {i + 1}. {FormatPokemon(pk)}");
    }
}

static void PrintBoxPreview(SaveFile sav, int limit)
{
    Console.WriteLine();
    Console.WriteLine($"First Box Slots (up to {limit}):");

    if (!sav.HasBox)
    {
        Console.WriteLine("  (no box storage)");
        return;
    }

    int shown = 0;
    for (int box = 0; box < sav.BoxCount && shown < limit; box++)
    {
        for (int slot = 0; slot < sav.BoxSlotCount && shown < limit; slot++)
        {
            var pk = sav.GetBoxSlotAtIndex(box, slot);
            if (pk.Species == 0)
                continue;

            Console.WriteLine($"  B{box + 1:D2} S{slot + 1:D2}: {FormatPokemon(pk)}");
            shown++;
        }
    }

    if (shown == 0)
        Console.WriteLine("  (empty)");
}

static string FormatPokemon(PKM pk)
{
    var species = FormatSpecies(pk);
    var nickname = string.IsNullOrWhiteSpace(pk.Nickname) ? species : pk.Nickname;
    var egg = pk.IsEgg ? " Egg" : string.Empty;
    return $"{nickname} [{species}] Lv.{pk.CurrentLevel} {FormatGender(pk.Gender)} {pk.Nature}{egg} PID:{pk.PID:X8}";
}

static string FormatSpecies(PKM pk)
{
    var language = GetDisplayLanguage(pk.Language);
    var species = SpeciesName.GetSpeciesNameGeneration(pk.Species, language, pk.Format);
    return string.IsNullOrWhiteSpace(species) ? $"#{pk.Species}" : species;
}

static int GetDisplayLanguage(int language)
{
    if (IsDefinedLanguage(language))
        return language;
    return (int)LanguageID.English;
}

static string FormatLanguage(int language)
{
    if (IsDefinedLanguage(language))
        return $"{(LanguageID)language} ({language})";
    return language.ToString();
}

static bool IsDefinedLanguage(int language)
{
    if (language is < byte.MinValue or > byte.MaxValue)
        return false;

    return Enum.IsDefined((LanguageID)(byte)language);
}

static string FormatGender(byte gender)
{
    if (gender < GameInfo.GenderSymbolASCII.Count)
        return $"{GameInfo.GenderSymbolASCII[gender]} ({gender})";
    return gender.ToString();
}

static int CountStoredPokemon(SaveFile sav)
{
    if (!sav.HasBox)
        return 0;

    return sav.BoxData.Count(static pk => pk.Species != 0);
}
