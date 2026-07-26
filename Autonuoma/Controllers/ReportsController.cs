namespace Org.Ktu.Isk.P175B602.Autonuoma.Controllers;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Org.Ktu.Isk.P175B602.Autonuoma.Repositories;
using PrenumeratosReport = Org.Ktu.Isk.P175B602.Autonuoma.Models.PrenumeratosReport;

public class ReportsController : ControllerBase
{
	/// <summary>
	/// Prenumeratų ataskaitos generavimas su filtrais.
	/// </summary>
	[HttpGet]
	public ActionResult Prenumeratos(DateTime? dateFrom, DateTime? dateTo, string[] SelectedPlans, int? BusenaFilter)
	{
		// Inicializuojame modelį ir filtrų reikšmes
		var report = new PrenumeratosReport.Report();
		report.DateFrom = dateFrom;
		report.DateTo = dateTo;
		report.SelectedPlans = SelectedPlans;
		report.BusenaFilter = BusenaFilter;
		
		// Užkrauname filtrų sąrašus
		report.Planai = AtaskaitaRepo.GetPlanaiList();
		report.Busenos = new List<SelectListItem> {
			new SelectListItem { Text = "Aktyvi", Value = "1" },
			new SelectListItem { Text = "Atšaukta", Value = "0" }
		};

		// Jei filtrai tušti (pradinis krovimas), duomenų netraukiame
		if (dateFrom == null && dateTo == null && (SelectedPlans == null || SelectedPlans.Length == 0) && BusenaFilter == null)
		{
			report.Prenumeratos = new List<PrenumeratosReport.Prenumerata>();
			return View(report);
		}

		// Koreguojame pabaigos datą, kad apimtų pilną parą
		DateTime? dateToFull = dateTo?.AddHours(23).AddMinutes(59).AddSeconds(59);

		// Gauname ataskaitos duomenis
		report.Prenumeratos = AtaskaitaRepo.GetPrenumeratos(dateFrom, dateToFull, SelectedPlans, BusenaFilter);

		// Skaičiuojame bendrą statistiką suvestinei
		if(report.Prenumeratos.Any()) {
			report.VisoSutartys = report.Prenumeratos.Count;
			report.BendraSuma = report.Prenumeratos.Sum(x => x.Kaina);
			report.MaksimaliKaina = report.Prenumeratos.Max(x => x.Kaina);
		}

		return View(report);
	}
}