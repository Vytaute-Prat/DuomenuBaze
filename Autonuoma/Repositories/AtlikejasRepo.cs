namespace Org.Ktu.Isk.P175B602.Autonuoma.Repositories;

using Org.Ktu.Isk.P175B602.Autonuoma.Models;

/// <summary>
/// Repozitorija, atsakinga už CRUD operacijas su 'Atlikejai' lentele duomenų bazėje.
/// Paveldi iš RepoBase, kuris suteikia prieigą prie Sql pagalbinių metodų.
/// </summary>
public class AtlikejasRepo : RepoBase
{
    /// <summary>
    /// Grąžina visų atlikėjų sąrašą iš duomenų bazės.
    /// Rezultatai rūšiuojami pagal ID didėjimo tvarka.
    /// </summary>
    /// <returns>Atlikėjų sąrašas su visais užpildytais laukais.</returns>
    public static List<Atlikejas> List()
    {
        var query = $@"SELECT * FROM `{Config.TblPrefix}atlikejai` ORDER BY id ASC";
        var drc = Sql.Query(query);

        var result =
            Sql.MapAll<Atlikejas>(drc, (dre, t) => {
                t.Id = dre.From<int>("id");
                t.SceninisVardas = dre.From<string>("Sceninis_vardas");
                t.vardasPavarde = dre.From<string>("Vardas_pavarde");
                t.Bio = dre.From<string>("Bio");
                t.Atliekamaszanras = dre.From<string>("Atliekamas_zanras");
                t.ProfilioNuotrauka = dre.From<string>("Profilio_nuotrauka");
                t.SekejuSkaicius = dre.From<int>("Sekeju_skaicius");
                t.Salis = dre.From<string>("Salis");
            });

        return result;
    }

    /// <summary>
    /// Ieško vieno atlikėjo pagal jo ID.
    /// </summary>
    /// <param name="id">Atlikėjo pirminis raktas duomenų bazėje.</param>
    /// <returns>Rastas Atlikejas objektas arba null, jei įrašas nerastas.</returns>
    public static Atlikejas Find(string id)
    {
        var query = $@"SELECT * FROM `{Config.TblPrefix}atlikejai` WHERE id=?id";

        var drc =
            Sql.Query(query, args => {
                args.Add("?id", id);
            });

        if( drc.Count > 0 )
        {
            var result =
                Sql.MapOne<Atlikejas>(drc, (dre, t) => {
                    t.Id = dre.From<int>("id");
                    t.SceninisVardas = dre.From<string>("Sceninis_vardas");
                    t.vardasPavarde = dre.From<string>("Vardas_pavarde");
                    t.Bio = dre.From<string>("Bio");
                    t.Atliekamaszanras = dre.From<string>("Atliekamas_zanras");
                    t.ProfilioNuotrauka = dre.From<string>("Profilio_nuotrauka");
                    t.SekejuSkaicius = dre.From<int>("Sekeju_skaicius");
                    t.Salis = dre.From<string>("Salis");
                });

            return result;
        }

        return null;
    }

    /// <summary>
    /// Įterpia naują atlikėjo įrašą į duomenų bazę.
    /// ID generuojamas automatiškai duomenų bazės (AUTO_INCREMENT), todėl neperduodamas.
    /// </summary>
    /// <param name="atlikejas">Atlikejas objektas su užpildytais laukais, kurie bus įrašyti.</param>
    public static void Insert(Atlikejas atlikejas)
    {
        var query =
            $@"INSERT INTO `{Config.TblPrefix}atlikejai`
            (
                Sceninis_vardas,
                Vardas_pavarde,
                Bio,
                Atliekamas_zanras,
                Profilio_nuotrauka,
                Sekeju_skaicius,
                Salis
            )
            VALUES(
                ?sceninisVardas,
                ?vardasPavarde,
                ?bio,
                ?atliekamaszanras,
                ?profilioNuotrauka,
                ?sekejuSkaicius,
                ?salis
            )";

        Sql.Insert(query, args => {
            args.Add("?sceninisVardas", atlikejas.SceninisVardas);
            args.Add("?vardasPavarde", atlikejas.vardasPavarde);
            args.Add("?bio", atlikejas.Bio);
            args.Add("?atliekamaszanras", atlikejas.Atliekamaszanras);
            args.Add("?profilioNuotrauka", atlikejas.ProfilioNuotrauka);
            args.Add("?sekejuSkaicius", atlikejas.SekejuSkaicius);
            args.Add("?salis", atlikejas.Salis);
        });
    }

    /// <summary>
    /// Atnaujina esamo atlikėjo duomenis duomenų bazėje pagal atlikėjo ID.
    /// Visi laukai perrašomi naujomis reikšmėmis iš perduoto objekto.
    /// </summary>
    /// <param name="atlikejas">Atlikejas objektas su atnaujintais laukais. Id turi atitikti esamą įrašą.</param>
    public static void Update(Atlikejas atlikejas)
    {
        var query =
            $@"UPDATE `{Config.TblPrefix}atlikejai`
            SET
                Sceninis_vardas=?sceninisVardas,
                Vardas_pavarde=?vardasPavarde,
                Bio=?bio,
                Atliekamas_zanras=?atliekamaszanras,
                Profilio_nuotrauka=?profilioNuotrauka,
                Sekeju_skaicius=?sekejuSkaicius,
                Salis=?salis
            WHERE
                id=?id";

        Sql.Update(query, args => {
            args.Add("?id", atlikejas.Id);
            args.Add("?sceninisVardas", atlikejas.SceninisVardas);
            args.Add("?vardasPavarde", atlikejas.vardasPavarde);
            args.Add("?bio", atlikejas.Bio);
            args.Add("?atliekamaszanras", atlikejas.Atliekamaszanras);
            args.Add("?profilioNuotrauka", atlikejas.ProfilioNuotrauka);
            args.Add("?sekejuSkaicius", atlikejas.SekejuSkaicius);
            args.Add("?salis", atlikejas.Salis);
        });
    }

    /// <summary>
    /// Ištrina atlikėjo įrašą iš duomenų bazės pagal jo ID.
    /// </summary>
    /// <param name="id">Trinamo atlikėjo pirminis raktas.</param>
    public static void Delete(string id)
    {
        var query = $@"DELETE FROM `{Config.TblPrefix}atlikejai` WHERE id=?id";
        Sql.Delete(query, args => {
            args.Add("?id", id);
        });
    }
}