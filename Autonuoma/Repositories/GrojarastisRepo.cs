namespace Org.Ktu.Isk.P175B602.Autonuoma.Repositories;

using Org.Ktu.Isk.P175B602.Autonuoma.Models.Grojarastis;

/// <summary>
/// Repozitorija, atsakinga už CRUD operacijas su 'Grojarasciai' ir 'Grojarascio_dainos'
/// lentelėmis duomenų bazėje. Paveldi iš RepoBase, kuris suteikia prieigą prie Sql pagalbinių metodų.
/// </summary>
public class GrojarastisRepo : RepoBase
{
    /// <summary>
    /// Grąžina visų grojaraščių sąrašą, skirtą rodymui sąrašo vaizde (List).
    /// Naudoja LEFT JOIN su vartotojų lentele, kad kartu gautų vartotojo slapyvardį.
    /// Rezultatai rūšiuojami pagal ID mažėjimo tvarka (naujausi viršuje).
    /// Jei užklausa grąžina null, grąžinamas tuščias sąrašas.
    /// </summary>
    /// <returns>GrojarastisL objektų sąrašas su užpildytu Vartotojas lauku.</returns>
    public static List<GrojarastisL> ListGrojarastis()
    {
        var query = $@"SELECT g.*, v.Vartotojo_slapyvardis AS vartotojas 
                       FROM `grojarasciai` g 
                       LEFT JOIN `vartotojai` v ON g.fk_Vartotojas = v.id 
                       ORDER BY g.id DESC";

        var drc = Sql.Query(query, args => {});
        if (drc == null) return new List<GrojarastisL>();

        return Sql.MapAll<GrojarastisL>(drc, (dre, t) => {
            t.Id = dre.From<int>("id");
            t.Pavadinimas = dre.From<string>("Grojarascio_pavadinimas") ?? "";
            t.Data = dre.From<DateTime?>("Sukurimo_data") ?? DateTime.Now;
            t.Vartotojas = dre.From<string>("vartotojas") ?? "Nėra";
            t.DainuSkaicius = dre.From<int>("Dainu_skaicius");
            // Matomumas DB saugomas kaip bool; konvertuojamas į tekstą rodymui
            t.Matomumas = dre.From<bool>("Matomumas") ? "Viešas" : "Privatus";
        });
    }

    /// <summary>
    /// Ieško vieno grojaraščio pagal jo ID ir grąžina jį kaip GrojarastisCE modelį,
    /// skirtą kūrimo/redagavimo formai (Create/Edit).
    /// </summary>
    /// <param name="id">Grojaraščio pirminis raktas duomenų bazėje.</param>
    /// <returns>GrojarastisCE objektas su užpildytu Grojarastis lauku arba null, jei nerastas.</returns>
    public static GrojarastisCE FindGrojarastisCE(int id)
    {
        var query = $@"SELECT * FROM `grojarasciai` WHERE id=?id";
        var drc = Sql.Query(query, args => args.Add("?id", id));

        return Sql.MapOne<GrojarastisCE>(drc, (dre, t) => {
            var g = t.Grojarastis;
            g.Id = dre.From<int>("id");
            g.Pavadinimas = dre.From<string>("Grojarascio_pavadinimas") ?? "";
            g.Sukurimo_Data = dre.From<DateTime?>("Sukurimo_data") ?? DateTime.Now;
            g.Atnaujinimo_Data = dre.From<DateTime?>("Atnaujinimo_data") ?? DateTime.Now;
            g.Matomumas = dre.From<bool>("Matomumas");
            g.Trumpas_aprasymas = dre.From<string>("Trumpas_aprasymas");
            g.Virselio_nuotrauka = dre.From<string>("Virselio_nuotrauka");
            g.Sekeju_skaicius = dre.From<int>("Sekeju_skaičius");
            g.Bendra_trukme = dre.From<int>("Bendra_trukme");
            g.Dainu_skaicius = dre.From<int>("Dainu_skaicius");
            g.Fk_Vartotojas = dre.From<int>("fk_Vartotojas");
        });
    }

    /// <summary>
    /// Grąžina visų dainų, priklausančių konkrečiam grojaraščiui, sąrašą.
    /// Rezultatai rūšiuojami pagal poziciją grojaraštyje didėjimo tvarka.
    /// </summary>
    /// <param name="grojarastisId">Grojaraščio ID, kurio dainos ieškoma.</param>
    /// <returns>GrojarascioDainaM objektų sąrašas su užpildytais FkDaina, EilesNr ir Pridejimo_data laukais.</returns>
    public static List<GrojarastisCE.GrojarascioDainaM> ListGrojarascioDaina(int grojarastisId)
    {
        var query = $@"SELECT * FROM `grojarascio_dainos` WHERE fk_Grojaraštis = ?id ORDER BY Pozicija_grojarastyje ASC";
        var drc = Sql.Query(query, args => args.Add("?id", grojarastisId));

        return Sql.MapAll<GrojarastisCE.GrojarascioDainaM>(drc, (dre, t) => {
            t.FkDaina = dre.From<int>("fk_Daina");
            t.EilesNr = dre.From<int>("Pozicija_grojarastyje");
            t.Pridejimo_data = dre.From<DateTime>("Pridejimo_data");
        });
    }

    /// <summary>
    /// Atnaujina esamo grojaraščio duomenis duomenų bazėje pagal grojaraščio ID.
    /// Atnaujinimo data visada nustatoma į dabartinį laiką (DateTime.Now), nepriklausomai nuo formos reikšmės.
    /// Dainų skaičius perskaičiuojamas automatiškai pagal Dainos sąrašo elementų kiekį.
    /// </summary>
    /// <param name="grojCE">GrojarastisCE objektas su atnaujintais duomenimis.</param>
    public static void UpdateGrojarastis(GrojarastisCE grojCE)
    {
        var query = $@"UPDATE `grojarasciai` SET 
            Grojarascio_pavadinimas=?pav, Sukurimo_data=?suk, Atnaujinimo_data=?atn, Matomumas=?mat, 
            Trumpas_aprasymas=?apr, Virselio_nuotrauka=?foto, Sekeju_skaičius=?sek, Bendra_trukme=?tru, Dainu_skaicius=?dainos, fk_Vartotojas=?vart 
            WHERE id=?id";

        Sql.Update(query, args => {
            var g = grojCE.Grojarastis;
            args.Add("?id", g.Id);
            args.Add("?pav", g.Pavadinimas);
            args.Add("?suk", g.Sukurimo_Data);
            // Atnaujinimo data visada nustatoma į dabar, o ne imama iš formos
            args.Add("?atn", DateTime.Now);
            args.Add("?mat", g.Matomumas);
            args.Add("?apr", g.Trumpas_aprasymas);
            args.Add("?foto", g.Virselio_nuotrauka);
            args.Add("?sek", g.Sekeju_skaicius);
            args.Add("?tru", g.Bendra_trukme);
            // Dainų skaičius skaičiuojamas pagal realų sąrašo dydį, o ne laukų reikšmę
            args.Add("?dainos", grojCE.Dainos.Count);
            args.Add("?vart", g.Fk_Vartotojas);
        });
    }

    /// <summary>
    /// Įterpia vieną dainos ir grojaraščio ryšio įrašą į tarpinę 'grojarascio_dainos' lentelę.
    /// Kviečiamas po grojaraščio išsaugojimo, iteruojant per kiekvieną dainą.
    /// </summary>
    /// <param name="grojarastisId">Grojaraščio ID, prie kurio pridedama daina.</param>
    /// <param name="gd">GrojarascioDainaM objektas su dainos ID, eilės numeriu ir pridėjimo data.</param>
    public static void InsertGrojarascioDaina(int grojarastisId, GrojarastisCE.GrojarascioDainaM gd)
    {
        var query = $@"INSERT INTO `grojarascio_dainos` 
                       (fk_Grojaraštis, fk_Daina, Pozicija_grojarastyje, Pridejimo_data) 
                       VALUES (?fk_g, ?fk_d, ?poz, ?dat)";

        Sql.Insert(query, args => {
            args.Add("?fk_g", grojarastisId);
            args.Add("?fk_d", gd.FkDaina);
            args.Add("?poz", gd.EilesNr);
            args.Add("?dat", gd.Pridejimo_data);
        });
    }

    /// <summary>
    /// Ištrina visas dainas iš tarpinės 'grojarascio_dainos' lentelės, priklausančias konkrečiam grojaraščiui.
    /// Paprastai kviečiamas prieš iš naujo įterpiant atnaujintą dainų sąrašą (Delete + Insert strategija).
    /// </summary>
    /// <param name="id">Grojaraščio ID, kurio visos dainos bus ištrintos.</param>
    public static void DeleteGrojarascioDainaForGrojarastis(int id)
    {
        var query = $@"DELETE FROM `grojarascio_dainos` WHERE fk_Grojaraštis=?fkid";
        Sql.Delete(query, args => args.Add("?fkid", id));
    }

    /// <summary>
    /// Įterpia naują grojaraštį į duomenų bazę ir grąžina jo automatiškai sugeneruotą ID.
    /// Dainų skaičius nustatomas pagal Dainos sąrašo elementų kiekį perduotame objekte.
    /// </summary>
    /// <param name="grojCE">GrojarastisCE objektas su užpildytais grojaraščio duomenimis.</param>
    /// <returns>Naujai sukurto grojaraščio pirminis raktas (int).</returns>
    public static int InsertGrojarastis(GrojarastisCE grojCE)
    {
        var query = $@"INSERT INTO `grojarasciai` 
            (Grojarascio_pavadinimas, Sukurimo_data, Atnaujinimo_data, Matomumas, Trumpas_aprasymas, Virselio_nuotrauka, Sekeju_skaičius, Bendra_trukme, Dainu_skaicius, fk_Vartotojas) 
            VALUES (?pav, ?suk, ?atn, ?mat, ?apr, ?foto, ?sek, ?tru, ?dainos, ?vart)";

        var id = Sql.Insert(query, args => {
            var g = grojCE.Grojarastis;
            args.Add("?pav", g.Pavadinimas);
            args.Add("?suk", g.Sukurimo_Data);
            args.Add("?atn", g.Atnaujinimo_Data);
            args.Add("?mat", g.Matomumas);
            args.Add("?apr", g.Trumpas_aprasymas);
            args.Add("?foto", g.Virselio_nuotrauka);
            args.Add("?sek", g.Sekeju_skaicius);
            args.Add("?tru", g.Bendra_trukme);
            args.Add("?dainos", grojCE.Dainos.Count);
            args.Add("?vart", g.Fk_Vartotojas);
        });

        return (int)id;
    }

    /// <summary>
    /// Ištrina grojaraščio įrašą iš duomenų bazės pagal jo ID.
    /// Prieš kviečiant šį metodą rekomenduojama ištrinti susijusius įrašus
    /// iš 'grojarascio_dainos' lentelės, kad nebūtų pažeisti FK apribojimai.
    /// </summary>
    /// <param name="id">Trinamo grojaraščio pirminis raktas.</param>
    public static void DeleteGrojarastis(int id)
    {
        var query = $@"DELETE FROM `grojarasciai` WHERE id=?id";
        Sql.Delete(query, args => args.Add("?id", id));
    }
}