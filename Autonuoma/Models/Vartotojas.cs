namespace Org.Ktu.Isk.P175B602.Autonuoma.Models;

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

/// <summary>
/// Modelis, reprezentuojantis vartotoją sistemoje.
/// Naudojamas saugoti ir perduoti vartotojo duomenis tarp duomenų bazės ir vartotojo sąsajos.
/// </summary>
public class Vartotojas
{
    /// <summary>
    /// Unikalus vartotojo identifikatorius duomenų bazėje (pirminis raktas).
    /// </summary>
    [Display(Name="ID")]
    public int Id { get; set; }

    /// <summary>
    /// Vartotojo slapyvardis (pseudonimas), naudojamas prisijungimui ir rodymui sistemoje.
    /// Laukas yra privalomas.
    /// </summary>
    [Display(Name="Slapyvardis")]
    [Required]
    public string Slapyvardis { get; set; }

    /// <summary>
    /// Tikrasis vartotojo vardas ir pavardė (pilnas vardas).
    /// Laukas yra privalomas.
    /// </summary>
    [Display(Name="Vardas ir Pavardė")]
    [Required]
    public string vardasPavarde { get; set; }

    /// <summary>
    /// Vartotojo gimimo data. Saugoma kaip nullable DateTime, nes laukas nėra privalomas.
    /// Rodoma formatu "yyyy-MM-dd" (pvz., 1995-06-20).
    /// </summary>
    [Display(Name="Gimimo data")]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}")]
    public DateTime? GimimoData { get; set; }

    /// <summary>
    /// Vartotojo telefono numeris ryšiui.
    /// Laukas yra privalomas.
    /// </summary>
    [Display(Name="Telefonas")]
    [Required]
    public string Telefonas { get; set; }

    /// <summary>
    /// Vartotojo elektroninio pašto adresas. Naudojamas prisijungimui ir pranešimams.
    /// Tikrinama, ar formatas atitinka el. pašto adreso struktūrą (EmailAddress atributas).
    /// Laukas yra privalomas.
    /// </summary>
    [Display(Name="Elektroninis paštas")]
    [EmailAddress]
    [Required]
    public string Epastas { get; set; }

    /// <summary>
    /// Vartotojo slaptažodis. Turėtų būti saugomas užkoduotas (hash), ne grynuoju tekstu.
    /// Laukas yra privalomas.
    /// </summary>
    [Display(Name="Slaptažodis")]
    [Required]
    public string Slaptazodis { get; set; }

    /// <summary>
    /// Šalis, kurioje gyvena arba iš kurios yra vartotojas.
    /// Laukas nėra privalomas.
    /// </summary>
    [Display(Name="Šalis")]
    public string Salis { get; set; }

    /// <summary>
    /// Paskyros sukūrimo data. Saugoma kaip nullable DateTime.
    /// Rodoma formatu "yyyy-MM-dd" (pvz., 2024-01-15).
    /// Laukas yra privalomas.
    /// </summary>
    [Display(Name="Sukūrimo data")]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}")]
    [Required]
    public DateTime? SukurimoData { get; set; }

    /// <summary>
    /// Paskyros būsena: true – paskyra aktyvi, false – paskyra neaktyvi (užblokuota arba išjungta).
    /// Numatytoji reikšmė – false.
    /// </summary>
    [Display(Name="Aktyvus")]
    public bool PaskyrosBusena { get; set; }
}