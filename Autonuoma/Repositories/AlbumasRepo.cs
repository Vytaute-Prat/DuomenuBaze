namespace Org.Ktu.Isk.P175B602.Autonuoma.Repositories;

using Org.Ktu.Isk.P175B602.Autonuoma.Models;

/// <summary>
/// Repozitorija, atsakinga už CRUD operacijas su 'Albumai' lentele duomenų bazėje.
/// Paveldi iš RepoBase, kuris suteikia prieigą prie Sql pagalbinių metodų.
/// </summary>
public class AlbumasRepo : RepoBase
{
    /// <summary>
    /// Grąžina visų albumų sąrašą iš duomenų bazės.
    /// Naudoja LEFT JOIN su atlikėjų lentele, kad kartu gautų atlikėjo sceninį vardą.
    /// Rezultatai rūšiuojami pagal ID didėjimo tvarka.
    /// </summary>
    /// <returns>Albumų sąrašas su užpildytu AtlikejasVardas lauku.</returns>
    public static List<Albumas> List()
    {
        var query = $@"SELECT 
                        a.*, 
                        atl.Sceninis_vardas AS atlikejo_vardas 
                    FROM `{Config.TblPrefix}albumai` a
                    LEFT JOIN `{Config.TblPrefix}Atlikejai` atl ON a.fk_Atlikėjas = atl.id 
                    ORDER BY a.id ASC";

        var drc = Sql.Query(query);

        var result =
            Sql.MapAll<Albumas>(drc, (dre, t) => {
                t.Id = dre.From<int>("id");
                t.Pavadinimas = dre.From<string>("Pavadinimas");
                t.IšleidimoData = dre.From<DateTime?>("Isleidimo_data");
                t.Nuotrauka = dre.From<string>("Virselio_nuotrauka");
                t.Trukme = dre.From<int>("Visa_trukme");
                t.AtlikejasId = dre.From<int>("fk_Atlikėjas");
                t.Zanras = dre.From<string>("Zanras");
                t.DainuSkaicius = dre.From<int>("Dainu_skaičius");
                t.AtlikejasVardas = dre.From<string>("atlikejo_vardas");
            });

        return result;
    }

    /// <summary>
    /// Ieško vieno albumo pagal jo ID.
    /// Naudoja LEFT JOIN su atlikėjų lentele, kad kartu gautų atlikėjo sceninį vardą.
    /// </summary>
    /// <param name="id">Albumo pirminis raktas duomenų bazėje.</param>
    /// <returns>Rastas Albumas objektas arba null, jei įrašas nerastas.</returns>
    public static Albumas Find(int id)
    {
        var query = $@"SELECT 
                        a.*, 
                        atl.Sceninis_vardas AS atlikejo_vardas 
                    FROM `{Config.TblPrefix}albumai` a
                    LEFT JOIN `{Config.TblPrefix}Atlikejai` atl ON a.fk_Atlikėjas = atl.id 
                    WHERE a.id=?id";

        var drc = Sql.Query(query, args => args.Add("?id", id));

        if( drc.Count > 0 )
        {
            var result =
                Sql.MapOne<Albumas>(drc, (dre, t) => {
                    t.Id = dre.From<int>("id");
                    t.Pavadinimas = dre.From<string>("Pavadinimas");
                    t.IšleidimoData = dre.From<DateTime?>("Isleidimo_data");
                    t.Nuotrauka = dre.From<string>("Virselio_nuotrauka");
                    t.Trukme = dre.From<int>("Visa_trukme");
                    t.AtlikejasId = dre.From<int>("fk_Atlikėjas");
                    t.Zanras = dre.From<string>("Zanras");
                    t.DainuSkaicius = dre.From<int>("Dainu_skaičius");
                    t.AtlikejasVardas = dre.From<string>("atlikejo_vardas");
                });

            return result;
        }

        return null;
    }

    /// <summary>
    /// Įterpia naują albumo įrašą į duomenų bazę.
    /// ID generuojamas automatiškai duomenų bazės (AUTO_INCREMENT), todėl neperduodamas.
    /// </summary>
    /// <param name="albumas">Albumas objektas su užpildytais laukais, kurie bus įrašyti.</param>
    public static void Insert(Albumas albumas)
    {
        var query =
            $@"INSERT INTO `{Config.TblPrefix}albumai`
            (
                Pavadinimas,
                Isleidimo_data,
                Virselio_nuotrauka,
                Visa_trukme,
                fk_Atlikėjas,
                Zanras,
                Dainu_skaičius
            )
            VALUES(
                ?pavadinimas,
                ?isleidimoData,
                ?nuotrauka,
                ?trukme,
                ?atlikejasId,
                ?zanras,
                ?dainuSkaicius
            )";

        Sql.Insert(query, args => {
            args.Add("?pavadinimas", albumas.Pavadinimas);
            args.Add("?isleidimoData", albumas.IšleidimoData);
            args.Add("?nuotrauka", albumas.Nuotrauka);
            args.Add("?trukme", albumas.Trukme);
            args.Add("?atlikejasId", albumas.AtlikejasId);
            args.Add("?zanras", albumas.Zanras);
            args.Add("?dainuSkaicius", albumas.DainuSkaicius);
        });
    }

    /// <summary>
    /// Atnaujina esamo albumo duomenis duomenų bazėje pagal albumo ID.
    /// Visi laukai perrašomi naujomis reikšmėmis iš perduoto objekto.
    /// </summary>
    /// <param name="albumas">Albumas objektas su atnaujintais laukais. Id turi atitikti esamą įrašą.</param>
    public static void Update(Albumas albumas)
    {
        var query =
            $@"UPDATE `{Config.TblPrefix}albumai`
            SET
                Pavadinimas=?pavadinimas,
                Isleidimo_data=?isleidimoData,
                Virselio_nuotrauka=?nuotrauka,
                Visa_trukme=?trukme,
                fk_Atlikėjas=?atlikejasId,
                Zanras=?zanras,
                Dainu_skaičius=?dainuSkaicius
            WHERE
                id=?id";

        Sql.Update(query, args => {
            args.Add("?id", albumas.Id);
            args.Add("?pavadinimas", albumas.Pavadinimas);
            args.Add("?isleidimoData", albumas.IšleidimoData);
            args.Add("?nuotrauka", albumas.Nuotrauka);
            args.Add("?trukme", albumas.Trukme);
            args.Add("?atlikejasId", albumas.AtlikejasId);
            args.Add("?zanras", albumas.Zanras);
            args.Add("?dainuSkaicius", albumas.DainuSkaicius);
        });
    }

    /// <summary>
    /// Ištrina albumo įrašą iš duomenų bazės pagal jo ID.
    /// </summary>
    /// <param name="id">Trinamo albumo pirminis raktas.</param>
    public static void Delete(int id)
    {
        var query = $@"DELETE FROM `{Config.TblPrefix}albumai` WHERE id=?id";
        Sql.Delete(query, args => args.Add("?id", id));
    }
}