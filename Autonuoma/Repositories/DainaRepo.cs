namespace Org.Ktu.Isk.P175B602.Autonuoma.Repositories;

using Org.Ktu.Isk.P175B602.Autonuoma.Models;

/// <summary>
/// Repozitorija, atsakinga už CRUD operacijas su 'Dainos' lentele duomenų bazėje.
/// Paveldi iš RepoBase, kuris suteikia prieigą prie Sql pagalbinių metodų.
/// </summary>
public class DainaRepo : RepoBase
{
    /// <summary>
    /// Grąžina visų dainų sąrašą iš duomenų bazės.
    /// Naudoja LEFT JOIN su atlikėjų ir albumų lentelėmis, kad kartu gautų
    /// atlikėjo sceninį vardą ir albumo pavadinimą.
    /// Rezultatai rūšiuojami pagal ID didėjimo tvarka.
    /// </summary>
    /// <returns>Dainų sąrašas su užpildytais AtlikejasVardas ir AlbumasPavadinimas laukais.</returns>
    public static List<Daina> List()
    {
        var query = $@"SELECT 
                        d.*, 
                        atl.Sceninis_vardas AS atlikejo_vardas,
                        alb.Pavadinimas AS albumo_pavadinimas 
                    FROM `{Config.TblPrefix}dainos` d
                    LEFT JOIN `{Config.TblPrefix}Atlikejai` atl ON d.fk_Atlikėjas = atl.id 
                    LEFT JOIN `{Config.TblPrefix}albumai` alb ON d.fk_Albumas = alb.id
                    ORDER BY d.id ASC";

        var drc = Sql.Query(query);

        return Sql.MapAll<Daina>(drc, (dre, t) => {
            t.Id = dre.From<int>("id");
            t.DainosTekstas = dre.From<string>("Dainos_tekstas");
            t.Trukme = dre.From<int>("Trukme");
            t.IšleidimoData = dre.From<DateTime?>("Isleidimo_data");
            t.AtlikejasId = dre.From<int>("fk_Atlikėjas");
            t.AlbumasId = dre.From<int>("fk_Albumas");
            t.EksplicinisTurinys = dre.From<bool>("Eksplicitinis_turinys");
            t.AtlikejasVardas = dre.From<string>("atlikejo_vardas");
            t.AlbumasPavadinimas = dre.From<string>("albumo_pavadinimas");
        });
    }

    /// <summary>
    /// Ieško vienos dainos pagal jos ID.
    /// Naudoja LEFT JOIN su atlikėjų ir albumų lentelėmis, kad kartu gautų
    /// atlikėjo sceninį vardą ir albumo pavadinimą.
    /// </summary>
    /// <param name="id">Dainos pirminis raktas duomenų bazėje.</param>
    /// <returns>Rastas Daina objektas arba null, jei įrašas nerastas.</returns>
    public static Daina Find(int id)
    {
        var query = $@"SELECT 
                        d.*, 
                        atl.Sceninis_vardas AS atlikejo_vardas,
                        alb.Pavadinimas AS albumo_pavadinimas 
                    FROM `{Config.TblPrefix}dainos` d
                    LEFT JOIN `{Config.TblPrefix}Atlikejai` atl ON d.fk_Atlikėjas = atl.id 
                    LEFT JOIN `{Config.TblPrefix}albumai` alb ON d.fk_Albumas = alb.id
                    WHERE d.id=?id";

        var drc = Sql.Query(query, args => args.Add("?id", id));

        return Sql.MapOne<Daina>(drc, (dre, t) => {
            t.Id = dre.From<int>("id");
            t.DainosTekstas = dre.From<string>("Dainos_tekstas");
            t.Trukme = dre.From<int>("Trukme");
            t.IšleidimoData = dre.From<DateTime?>("Isleidimo_data");
            t.AtlikejasId = dre.From<int>("fk_Atlikėjas");
            t.AlbumasId = dre.From<int>("fk_Albumas");
            t.EksplicinisTurinys = dre.From<bool>("Eksplicitinis_turinys");
            t.AtlikejasVardas = dre.From<string>("atlikejo_vardas");
            t.AlbumasPavadinimas = dre.From<string>("albumo_pavadinimas");
        });
    }

    /// <summary>
    /// Įterpia naują dainos įrašą į duomenų bazę.
    /// ID generuojamas automatiškai duomenų bazės (AUTO_INCREMENT), todėl neperduodamas.
    /// Parametrų eiliškumas VALUES dalyje turi tiksliai sutapti su stulpelių sąrašu viršuje.
    /// </summary>
    /// <param name="daina">Daina objektas su užpildytais laukais, kurie bus įrašyti.</param>
    public static void Insert(Daina daina)
    {
        var query =
            $@"INSERT INTO `{Config.TblPrefix}dainos`
            (
                Dainos_tekstas,
                Trukme,
                Isleidimo_data,
                fk_Atlikėjas,
                fk_Albumas,
                Eksplicitinis_turinys
            )
            VALUES(
                ?tekstas,
                ?trukme,
                ?data,
                ?atlId,
                ?albId,
                ?eks
            )";

        Sql.Insert(query, args => {
            args.Add("?tekstas", daina.DainosTekstas);
            args.Add("?trukme", daina.Trukme);
            args.Add("?data", daina.IšleidimoData);
            args.Add("?atlId", daina.AtlikejasId);
            args.Add("?albId", daina.AlbumasId);
            args.Add("?eks", daina.EksplicinisTurinys);
        });
    }

    /// <summary>
    /// Atnaujina esamos dainos duomenis duomenų bazėje pagal dainos ID.
    /// Visi laukai perrašomi naujomis reikšmėmis iš perduoto objekto.
    /// </summary>
    /// <param name="daina">Daina objektas su atnaujintais laukais. Id turi atitikti esamą įrašą.</param>
    public static void Update(Daina daina)
    {
        var query =
            $@"UPDATE `{Config.TblPrefix}dainos`
            SET
                Dainos_tekstas=?tekstas,
                Trukme=?trukme,
                Isleidimo_data=?data,
                fk_Atlikėjas=?atlId,
                fk_Albumas=?albId,
                Eksplicitinis_turinys=?eks
            WHERE
                id=?id";

        Sql.Update(query, args => {
            args.Add("?id", daina.Id);
            args.Add("?tekstas", daina.DainosTekstas);
            args.Add("?trukme", daina.Trukme);
            args.Add("?data", daina.IšleidimoData);
            args.Add("?atlId", daina.AtlikejasId);
            args.Add("?albId", daina.AlbumasId);
            args.Add("?eks", daina.EksplicinisTurinys);
        });
    }

    /// <summary>
    /// Ištrina dainos įrašą iš duomenų bazės pagal jos ID.
    /// </summary>
    /// <param name="id">Trinamios dainos pirminis raktas.</param>
    public static void Delete(int id)
    {
        var query = $@"DELETE FROM `{Config.TblPrefix}dainos` WHERE id=?id";
        Sql.Delete(query, args => args.Add("?id", id));
    }
}