namespace Org.Ktu.Isk.P175B602.Autonuoma.Repositories;

using Microsoft.AspNetCore.Mvc.Rendering;
using PrenumeratosReport = Org.Ktu.Isk.P175B602.Autonuoma.Models.PrenumeratosReport;

/// <summary>
/// Repozitorija prenumeratų ataskaitos duomenims traukti.
/// </summary>
public class AtaskaitaRepo : RepoBase
{
	/// <summary>
	/// Ištraukia detalius sutarčių duomenis su grupių ir pogrupių sumomis.
	/// </summary>
	public static List<PrenumeratosReport.Prenumerata> GetPrenumeratos(DateTime? dateFrom, DateTime? dateTo, string[] planai, int? busena)
	{
		// Suformuojame SQL IN sąlygą kelių planų filtravimui
		bool hasPlans = planai != null && planai.Length > 0;
		string planaiIn = hasPlans ? "'" + string.Join("','", planai) + "'" : "''";
		
		// Dinaminiai SQL fragmentai, naudojami pagrindinėje ir sub-užklausose
		string planFilter = hasPlans ? $"AND pp.Plano_pavadinimas IN ({planaiIn})" : "";
		string planFilterSub1 = hasPlans ? $"AND pp2.Plano_pavadinimas IN ({planaiIn})" : "";
		string planFilterSub2 = hasPlans ? $"AND pp3.Plano_pavadinimas IN ({planaiIn})" : "";

		var query =
			$@"SELECT
				p.id, 
				CONCAT(v.Vardas_pavarde, ' (', v.Vartotojo_slapyvardis, ')') AS vartotojas,
				p.Sukurimo_data AS data, 
				YEAR(p.Sukurimo_data) AS metai,
				-- LEFT JOIN demonstravimas: apdorojame galimas NULL reikšmes mokėjimuose
				IFNULL(mb.Mokejimo_budo_pavadinimas, 'LAUKIA APMOKĖJIMO') AS mokejimo_budas,
				pp.Plano_pavadinimas AS planas, 
				pp.Prenumeratos_kaina AS kaina,
				IF(p.Prenumeratos_busena = 1, 'Aktyvi', 'Atšaukta') AS busena,
				
				-- Duomenys iš sub-užklausų (plano ir vartotojo lygio agregatai)
				grp.kiekis_grupeje, grp.suma_grupeje, grp.vidurkis_grupeje,
				u_grp.suma_vartotojo
				
			FROM `{Config.TblPrefix}prenumeratos` p
			INNER JOIN `{Config.TblPrefix}vartotojai` v ON v.id = p.fk_Vartotojas
			INNER JOIN `{Config.TblPrefix}prenumeratos_planai` pp ON pp.id = p.fk_Prenumeratos_planas
			LEFT JOIN `{Config.TblPrefix}mokejimo_budai` mb ON mb.id = p.fk_Mokejimo_budas
			
			-- Sub-užklausa viso plano statistikai (COUNT, SUM, AVG)
			LEFT JOIN (
				SELECT pp2.Plano_pavadinimas, COUNT(p2.id) AS kiekis_grupeje, SUM(pp2.Prenumeratos_kaina) AS suma_grupeje, AVG(pp2.Prenumeratos_kaina) AS vidurkis_grupeje
				FROM `{Config.TblPrefix}prenumeratos` p2
				INNER JOIN `{Config.TblPrefix}prenumeratos_planai` pp2 ON pp2.id = p2.fk_Prenumeratos_planas
				WHERE p2.Sukurimo_data >= IFNULL(?nuo, p2.Sukurimo_data) AND p2.Sukurimo_data <= IFNULL(?iki, p2.Sukurimo_data)
				AND (p2.Prenumeratos_busena = ?busena OR ?busena IS NULL)
				{planFilterSub1}
				GROUP BY pp2.Plano_pavadinimas
			) AS grp ON grp.Plano_pavadinimas = pp.Plano_pavadinimas
			
			-- Sub-užklausa konkretaus vartotojo sumai tam tikrame plane
			LEFT JOIN (
				SELECT p3.fk_Vartotojas, pp3.Plano_pavadinimas, SUM(pp3.Prenumeratos_kaina) as suma_vartotojo
				FROM `{Config.TblPrefix}prenumeratos` p3
				INNER JOIN `{Config.TblPrefix}prenumeratos_planai` pp3 ON pp3.id = p3.fk_Prenumeratos_planas
				WHERE p3.Sukurimo_data >= IFNULL(?nuo, p3.Sukurimo_data) AND p3.Sukurimo_data <= IFNULL(?iki, p3.Sukurimo_data)
				AND (p3.Prenumeratos_busena = ?busena OR ?busena IS NULL)
				{planFilterSub2}
				GROUP BY p3.fk_Vartotojas, pp3.Plano_pavadinimas
			) AS u_grp ON u_grp.fk_Vartotojas = v.id AND u_grp.Plano_pavadinimas = pp.Plano_pavadinimas
			
			WHERE p.Sukurimo_data >= IFNULL(?nuo, p.Sukurimo_data) AND p.Sukurimo_data <= IFNULL(?iki, p.Sukurimo_data)
			AND (p.Prenumeratos_busena = ?busena OR ?busena IS NULL)
			{planFilter}
			
			-- Rūšiavimas būtinas grupavimo logikai vaizde (View)
			ORDER BY pp.Plano_pavadinimas ASC, v.Vardas_pavarde ASC, p.Sukurimo_data DESC, pp.Prenumeratos_kaina ASC";

		// Vykdome parametrizuotą užklausą saugumui užtikrinti
		var drc = Sql.Query(query, args => { 
			args.Add("?nuo", dateFrom); 
			args.Add("?iki", dateTo); 
			args.Add("?busena", busena); 
		});
		
		// Duomenų susiejimas (mapping) su modelio objektais
		return Sql.MapAll<PrenumeratosReport.Prenumerata>(drc, (dre, t) => {
			t.Id = dre.From<int>("id"); 
			t.Vartotojas = dre.From<string>("vartotojas");
			t.Data = dre.From<DateTime>("data");
			t.Metai = dre.From<int>("metai");
			t.MokejimoBudas = dre.From<string>("mokejimo_budas");
			t.Planas = dre.From<string>("planas");
			t.Kaina = dre.From<decimal>("kaina");
			t.Busena = dre.From<string>("busena");
			t.KiekisGrupeje = dre.From<int>("kiekis_grupeje");
			t.SumaGrupeje = dre.From<decimal>("suma_grupeje");
			t.VidurkisGrupeje = dre.From<decimal>("vidurkis_grupeje");
			t.SumaVartotojo = dre.From<decimal>("suma_vartotojo");
		});
	}

	/// <summary>
	/// Ištraukia unikalius planų pavadinimus filtravimo formai.
	/// </summary>
	public static List<SelectListItem> GetPlanaiList()
	{
		var query = $@"SELECT DISTINCT Plano_pavadinimas FROM `{Config.TblPrefix}prenumeratos_planai` ORDER BY Plano_pavadinimas ASC";
		var drc = Sql.Query(query);
		return Sql.MapAll<SelectListItem>(drc, (dre, t) => {
			var pav = dre.From<string>("Plano_pavadinimas");
			t.Text = pav; t.Value = pav;
		});
	}
}