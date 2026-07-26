namespace Org.Ktu.Isk.P175B602.Autonuoma.Models.PrenumeratosReport;

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

/// <summary>
/// Vieno ataskaitos įrašo modelis.
/// </summary>
public class Prenumerata
{
	public int Id { get; set; } 
	public string Vartotojas { get; set; }
	public DateTime Data { get; set; }
	public int Metai { get; set; }
	public string MokejimoBudas { get; set; }
	public string Planas { get; set; }
	public decimal Kaina { get; set; }
	public string Busena { get; set; }

	// Agreguoti duomenys plano grupei
	public int KiekisGrupeje { get; set; }
	public decimal SumaGrupeje { get; set; }
	public decimal VidurkisGrupeje { get; set; }

	// Agreguoti duomenys konkrečiam vartotojui
	public decimal SumaVartotojo { get; set; }
}

/// <summary>
/// Visos ataskaitos puslapio modelis (filtrai ir rezultatai).
/// </summary>
public class Report
{
	// Filtravimo kriterijai
	[DataType(DataType.Date)]
	public DateTime? DateFrom { get; set; }

	[DataType(DataType.Date)]
	public DateTime? DateTo { get; set; }

	public string[] SelectedPlans { get; set; } 
	public int? BusenaFilter { get; set; }

	// Duomenys filtrų parinktims generuoti
	public List<SelectListItem> Planai { get; set; } 
	public List<SelectListItem> Busenos { get; set; } 
	
	// Ataskaitos rezultatai
	public List<Prenumerata> Prenumeratos { get; set; }

	// Bendra ataskaitos suvestinė (Grand Total)
	public int VisoSutartys { get; set; }
	public decimal BendraSuma { get; set; }
	public decimal MaksimaliKaina { get; set; }
}