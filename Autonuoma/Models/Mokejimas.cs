namespace Org.Ktu.Isk.P175B602.Autonuoma.Models;

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

/// <summary>
/// Modelis, reprezentuojantis mokėjimo būdą sistemoje.
/// Naudojamas saugoti ir perduoti mokėjimo būdo duomenis tarp duomenų bazės ir vartotojo sąsajos.
/// </summary>
public class Mokejimas
{
    /// <summary>
    /// Unikalus mokėjimo būdo identifikatorius duomenų bazėje (pirminis raktas).
    /// </summary>
    [Display(Name="Id")]
    public int Id { get; set; }

    /// <summary>
    /// Mokėjimo būdo pavadinimas (pvz., "Kredito kortelė", "PayPal", "Grynaisiais").
    /// Laukas yra privalomas.
    /// </summary>
    [Display(Name="Mokejimo_budo_pavadinimas")]
    [Required]
    public string Pavadinimas { get; set; }
}