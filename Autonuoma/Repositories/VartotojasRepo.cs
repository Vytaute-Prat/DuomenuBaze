namespace Org.Ktu.Isk.P175B602.Autonuoma.Repositories;

using Org.Ktu.Isk.P175B602.Autonuoma.Models;

/// <summary>
/// Repozitorija, atsakinga už CRUD operacijas su 'Vartotojai' lentele duomenų bazėje.
/// Paveldi iš RepoBase, kuris suteikia prieigą prie Sql pagalbinių metodų.
/// </summary>
public class VartotojasRepo : RepoBase
{
    /// <summary>
    /// Grąžina visų vartotojų sąrašą iš duomenų bazės.
    /// Rezultatai rūšiuojami pagal ID didėjimo tvarka.
    /// </summary>
    /// <returns>Vartotojas objektų sąrašas su visais užpildytais laukais.</returns>
    public static List<Vartotojas> List()
    {
        var query = $@"SELECT * FROM `{Config.TblPrefix}vartotojai` ORDER BY id ASC";
        var drc = Sql.Query(query);

        var result =
            Sql.MapAll<Vartotojas>(drc, (dre, t) => {
                t.Id = dre.From<int>("id");
                t.Slapyvardis = dre.From<string>("Vartotojo_slapyvardis");
                t.vardasPavarde = dre.From<string>("Vardas_pavarde");
                t.GimimoData = dre.From<DateTime>("Gimimo_data");
                t.Telefonas = dre.From<string>("Telefono_numeris");
                t.Epastas = dre.From<string>("El_pastas");
                t.Salis = dre.From<string>("Salis");
                t.SukurimoData = dre.From<DateTime>("Sukurimo_data");
                t.PaskyrosBusena = dre.From<bool>("Paskyros_busena");
                t.Slaptazodis = dre.From<string>("Slaptazodis");
            });

        return result;
    }

    /// <summary>
    /// Ieško vieno vartotojo pagal jo ID.
    /// </summary>
    /// <param name="id">Vartotojo pirminis raktas duomenų bazėje.</param>
    /// <returns>Rastas Vartotojas objektas arba null, jei įrašas nerastas.</returns>
    public static Vartotojas Find(string id)
    {
        var query = $@"SELECT * FROM `{Config.TblPrefix}vartotojai` WHERE id=?id";

        var drc =
            Sql.Query(query, args => {
                args.Add("?id", id);
            });

        if( drc.Count > 0 )
        {
            var result =
                Sql.MapOne<Vartotojas>(drc, (dre, t) => {
                    t.Id = dre.From<int>("id");
                    t.Slapyvardis = dre.From<string>("Vartotojo_slapyvardis");
                    t.vardasPavarde = dre.From<string>("Vardas_pavarde");
                    t.GimimoData = dre.From<DateTime>("Gimimo_data");
                    t.Telefonas = dre.From<string>("Telefono_numeris");
                    t.Epastas = dre.From<string>("El_pastas");
                    t.Salis = dre.From<string>("Salis");
                    t.SukurimoData = dre.From<DateTime>("Sukurimo_data");
                    t.PaskyrosBusena = dre.From<bool>("Paskyros_busena");
                    t.Slaptazodis = dre.From<string>("Slaptazodis");
                });

            return result;
        }

        return null;
    }

    /// <summary>
    /// Įterpia naują vartotojo įrašą į duomenų bazę.
    /// ID generuojamas automatiškai duomenų bazės (AUTO_INCREMENT), todėl neperduodamas.
    /// </summary>
    /// <param name="vartotojas">Vartotojas objektas su užpildytais laukais, kurie bus įrašyti.</param>
    public static void Insert(Vartotojas vartotojas)
    {
        var query =
            $@"INSERT INTO `{Config.TblPrefix}vartotojai`
            (
                Vartotojo_slapyvardis,
                Vardas_pavarde,
                Gimimo_data,
                Telefono_numeris,
                El_pastas,
                Salis,
                Sukurimo_data,
                Paskyros_busena,
                Slaptazodis
            )
            VALUES(
                ?slapyvardis,
                ?vardasPavarde,
                ?gimimoData,
                ?telefonas,
                ?epastas,
                ?salis,
                ?sukurimoData,
                ?paskyrosBusena,
                ?slaptazodis
            )";

        Sql.Insert(query, args => {
            args.Add("?slapyvardis", vartotojas.Slapyvardis);
            args.Add("?vardasPavarde", vartotojas.vardasPavarde);
            args.Add("?gimimoData", vartotojas.GimimoData);
            args.Add("?telefonas", vartotojas.Telefonas);
            args.Add("?epastas", vartotojas.Epastas);
            args.Add("?salis", vartotojas.Salis);
            args.Add("?sukurimoData", vartotojas.SukurimoData);
            args.Add("?paskyrosBusena", vartotojas.PaskyrosBusena);
            args.Add("?slaptazodis", vartotojas.Slaptazodis);
        });
    }

    /// <summary>
    /// Atnaujina esamo vartotojo duomenis duomenų bazėje pagal vartotojo ID.
    /// Visi laukai perrašomi naujomis reikšmėmis iš perduoto objekto.
    /// </summary>
    /// <param name="vartotojas">Vartotojas objektas su atnaujintais laukais. Id turi atitikti esamą įrašą.</param>
    public static void Update(Vartotojas vartotojas)
    {
        var query =
            $@"UPDATE `{Config.TblPrefix}vartotojai`
            SET
                Vartotojo_slapyvardis=?slapyvardis,
                Vardas_pavarde=?vardasPavarde,
                Gimimo_data=?gimimoData,
                Telefono_numeris=?telefonas,
                El_pastas=?epastas,
                Salis=?salis,
                Sukurimo_data=?sukurimoData,
                Paskyros_busena=?paskyrosBusena,
                Slaptazodis=?slaptazodis
            WHERE
                id=?id";

        Sql.Update(query, args => {
            args.Add("?id", vartotojas.Id);
            args.Add("?slapyvardis", vartotojas.Slapyvardis);
            args.Add("?vardasPavarde", vartotojas.vardasPavarde);
            args.Add("?gimimoData", vartotojas.GimimoData);
            args.Add("?telefonas", vartotojas.Telefonas);
            args.Add("?epastas", vartotojas.Epastas);
            args.Add("?salis", vartotojas.Salis);
            args.Add("?sukurimoData", vartotojas.SukurimoData);
            args.Add("?paskyrosBusena", vartotojas.PaskyrosBusena);
            args.Add("?slaptazodis", vartotojas.Slaptazodis);
        });
    }

    /// <summary>
    /// Ištrina vartotojo įrašą iš duomenų bazės pagal jo ID.
    /// </summary>
    /// <param name="id">Trinamo vartotojo pirminis raktas.</param>
    public static void Delete(string id)
    {
        var query = $@"DELETE FROM `{Config.TblPrefix}vartotojai` WHERE id=?id";
        Sql.Delete(query, args => {
            args.Add("?id", id);
        });
    }
}