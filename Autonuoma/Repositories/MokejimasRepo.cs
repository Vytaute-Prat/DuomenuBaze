namespace Org.Ktu.Isk.P175B602.Autonuoma.Repositories;

using Org.Ktu.Isk.P175B602.Autonuoma.Models;

/// <summary>
/// Repozitorija, atsakinga už CRUD operacijas su 'Mokejimo_budai' lentele duomenų bazėje.
/// Paveldi iš RepoBase, kuris suteikia prieigą prie Sql pagalbinių metodų.
/// </summary>
public class MokejimasRepo : RepoBase
{
    /// <summary>
    /// Grąžina visų mokėjimo būdų sąrašą iš duomenų bazės.
    /// Rezultatai rūšiuojami pagal ID didėjimo tvarka.
    /// </summary>
    /// <returns>Mokejimas objektų sąrašas su užpildytais Id ir Pavadinimas laukais.</returns>
    public static List<Mokejimas> List()
    {
        string query = $@"SELECT * FROM `{Config.TblPrefix}Mokejimo_budai` ORDER BY id ASC";
        var drc = Sql.Query(query);

        var result =
            Sql.MapAll<Mokejimas>(drc, (dre, t) => {
                t.Id = dre.From<int>("id");
                t.Pavadinimas = dre.From<string>("Mokejimo_budo_pavadinimas");
            });

        return result;
    }

    /// <summary>
    /// Ieško vieno mokėjimo būdo pagal jo ID.
    /// </summary>
    /// <param name="id">Mokėjimo būdo pirminis raktas duomenų bazėje.</param>
    /// <returns>Rastas Mokejimas objektas arba null, jei įrašas nerastas.</returns>
    public static Mokejimas Find(int id)
    {
        var query = $@"SELECT * FROM `{Config.TblPrefix}Mokejimo_budai` WHERE id=?id";
        var drc =
            Sql.Query(query, args => {
                args.Add("?id", id);
            });

        var result =
            Sql.MapOne<Mokejimas>(drc, (dre, t) => {
                t.Id = dre.From<int>("id");
                t.Pavadinimas = dre.From<string>("Mokejimo_budo_pavadinimas");
            });

        return result;
    }

    /// <summary>
    /// Atnaujina esamo mokėjimo būdo pavadinimą duomenų bazėje pagal jo ID.
    /// </summary>
    /// <param name="mokejimas">Mokejimas objektas su atnaujintu pavadinimu. Id turi atitikti esamą įrašą.</param>
    public static void Update(Mokejimas mokejimas)
    {
        var query =
            $@"UPDATE `{Config.TblPrefix}Mokejimo_budai` 
            SET 
                Mokejimo_budo_pavadinimas=?pavadinimas 
            WHERE 
                id=?id";

        Sql.Update(query, args => {
            args.Add("?pavadinimas", mokejimas.Pavadinimas);
            args.Add("?id", mokejimas.Id);
        });
    }

    /// <summary>
    /// Įterpia naują mokėjimo būdo įrašą į duomenų bazę.
    /// ID generuojamas automatiškai duomenų bazės (AUTO_INCREMENT), todėl neperduodamas.
    /// </summary>
    /// <param name="mokejimas">Mokejimas objektas su užpildytu Pavadinimas lauku.</param>
    public static void Insert(Mokejimas mokejimas)
    {
        var query = $@"INSERT INTO `{Config.TblPrefix}Mokejimo_budai` ( Mokejimo_budo_pavadinimas ) VALUES ( ?pavadinimas )";
        Sql.Insert(query, args => {
            args.Add("?pavadinimas", mokejimas.Pavadinimas);
        });
    }

    /// <summary>
    /// Ištrina mokėjimo būdo įrašą iš duomenų bazės pagal jo ID.
    /// </summary>
    /// <param name="id">Trinamo mokėjimo būdo pirminis raktas.</param>
    public static void Delete(int id)
    {
        var query = $@"DELETE FROM `{Config.TblPrefix}Mokejimo_budai` where id=?id";
        Sql.Delete(query, args => {
            args.Add("?id", id);
        });
    }
}