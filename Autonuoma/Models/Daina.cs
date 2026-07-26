namespace Org.Ktu.Isk.P175B602.Autonuoma.Models;

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

/// <summary>
/// Modelis, reprezentuojantis dainą sistemoje.
/// Naudojamas saugoti ir perduoti dainos duomenis tarp duomenų bazės ir vartotojo sąsajos.
/// </summary>
public class Daina
{
    /// <summary>
    /// Unikalus dainos identifikatorius duomenų bazėje (pirminis raktas).
    /// Laukas yra privalomas.
    /// </summary>
    [Display(Name="ID")]
    [Required]
    public int Id { get; set; }

    /// <summary>
    /// Pilnas dainos žodžių tekstas.
    /// Laukas yra privalomas.
    /// </summary>
    [Display(Name="Dainos tekstas")]
    [Required]
    public string DainosTekstas { get; set; }

    /// <summary>
    /// Dainos trukmė sekundėmis.
    /// Laukas yra privalomas.
    /// </summary>
    [Display(Name="Trukmė")]
    [Required]
    public int Trukme { get; set; }

    /// <summary>
    /// Užsienio raktas (FK) į albumo įrašą duomenų bazėje – nurodo, kuriam albumui priklauso daina.
    /// Laukas yra privalomas.
    /// </summary>
    [Display(Name="Albumas")]
    [Required]
    public int AlbumasId { get; set; }

    /// <summary>
    /// Dainos išleidimo data. Saugoma kaip nullable DateTime, nes data gali būti nežinoma.
    /// Rodoma formatu "yyyy-MM-dd" (pvz., 2024-03-15).
    /// Laukas yra privalomas.
    /// </summary>
    [Display(Name="Išleidimo data")]
    [Required]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}")]
    public DateTime? IšleidimoData { get; set; }

    /// <summary>
    /// Užsienio raktas (FK) į atlikėjo įrašą duomenų bazėje – nurodo, kas atlieka dainą.
    /// Laukas yra privalomas.
    /// </summary>
    [Display(Name="Atlikėjas")]
    [Required]
    public int AtlikejasId { get; set; }

    /// <summary>
    /// Atlikėjo vardas, skirtas tik rodymui vartotojo sąsajoje (nėra saugomas duomenų bazėje).
    /// Užpildomas iš susijusio atlikėjo objekto, kad nereikėtų papildomų užklausų rodant sąrašus.
    /// </summary>
    [Display(Name="Atlikėjas")]
    public string AtlikejasVardas { get; set; }

    /// <summary>
    /// Albumo pavadinimas, skirtas tik rodymui vartotojo sąsajoje (nėra saugomas duomenų bazėje).
    /// Užpildomas iš susijusio albumo objekto, kad nereikėtų papildomų užklausų rodant sąrašus.
    /// </summary>
    [Display(Name="Albumas")]
    public string AlbumasPavadinimas { get; set; }

    /// <summary>
    /// Nurodo, ar daina turi eksplicitinį (suaugusiems skirtą) turinį.
    /// Reikšmė true – turi, false – neturi. Numatytoji reikšmė – false.
    /// </summary>
    [Display(Name="Eksplicinis turinys")]
    public bool EksplicinisTurinys { get; set; }
}