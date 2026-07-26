namespace Org.Ktu.Isk.P175B602.Autonuoma.Models;

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

/// <summary>
/// Modelis, reprezentuojantis atlikėją sistemoje.
/// Naudojamas saugoti ir perduoti atlikėjo duomenis tarp duomenų bazės ir vartotojo sąsajos.
/// </summary>
public class Atlikejas
{
    /// <summary>
    /// Unikalus atlikėjo identifikatorius duomenų bazėje (pirminis raktas).
    /// </summary>
    [Display(Name="ID")]
    public int Id { get; set; }

    /// <summary>
    /// Atlikėjo sceninis vardas (pseudonimas), kurį jis naudoja viešai.
    /// Laukas yra privalomas.
    /// </summary>
    [Display(Name="Sceninis vardas")]
    [Required]
    public string SceninisVardas { get; set; }

    /// <summary>
    /// Trumpas atlikėjo aprašymas (biografija), pateikiamas jo profilyje.
    /// Laukas yra privalomas.
    /// </summary>
    [Display(Name="Bio")]
    [Required]
    public string Bio { get; set; }

    /// <summary>
    /// Muzikos žanras, kurį atlikėjas daugiausia atlieka (pvz., pop, rock, jazz).
    /// Laukas yra privalomas.
    /// </summary>
    [Display(Name="Atliekamas žanras")]
    [Required]
    public string Atliekamaszanras { get; set; }

    /// <summary>
    /// Atlikėjo profilio nuotraukos URL arba failo kelias.
    /// Laukas nėra privalomas – atlikėjas gali neturėti nuotraukos.
    /// </summary>
    [Display(Name="Profilio nuotrauka")]
    public string ProfilioNuotrauka { get; set; }

    /// <summary>
    /// Atlikėjo sekėjų (fanų) skaičius platformoje.
    /// Laukas nėra privalomas, numatytoji reikšmė – 0.
    /// </summary>
    [Display(Name="Sekėjų skaičius")]
    public int SekejuSkaicius { get; set; }

    /// <summary>
    /// Tikrasis atlikėjo vardas ir pavardė (pilnas vardas).
    /// Laukas yra privalomas.
    /// </summary>
    [Display(Name="Vardas ir Pavardė")]
    [Required]
    public string vardasPavarde { get; set; }

    /// <summary>
    /// Šalis, iš kurios yra atlikėjas arba kurioje jis veikia.
    /// Laukas nėra privalomas.
    /// </summary>
    [Display(Name="Šalis")]
    public string Salis { get; set; }
}