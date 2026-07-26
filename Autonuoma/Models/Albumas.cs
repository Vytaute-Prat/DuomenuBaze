namespace Org.Ktu.Isk.P175B602.Autonuoma.Models;

using System.ComponentModel.DataAnnotations;

public class Albumas
{
	[Display(Name = "ID")]
	[Required]
	public int Id { get; set; }

	[Display(Name = "Pavadinimas")]
	[Required]
	public string Pavadinimas { get; set; }

	[Display(Name = "Išleidimo data")]
	[Required]
	[DataType(DataType.Date)]
	[DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}")]
	public DateTime? IšleidimoData { get; set; }

	[Display(Name = "Nuotrauka")]
	public string Nuotrauka { get; set; }

	[Display(Name = "Trukmė")]
	[Required]
	[Range(0, int.MaxValue, ErrorMessage = "Reikšmė negali būti neigiama")]
	public int Trukme { get; set; }

	// Išorinis raktas į atlikėją
	[Display(Name = "Atlikėjas")]
	[Required]
	public int AtlikejasId { get; set; }

	[Display(Name = "Žanras")]
	[Required]
	public string Zanras { get; set; }

	[Display(Name = "Dainų skaičius")]
	[Range(0, int.MaxValue, ErrorMessage = "Reikšmė negali būti neigiama")]
	public int DainuSkaicius { get; set; }

	// Atlikėjo sceninis vardas - naudojamas tik rodymui sąraše, nesaugomas DB
	[Display(Name = "Atlikėjas")]
	public string AtlikejasVardas { get; set; }
}