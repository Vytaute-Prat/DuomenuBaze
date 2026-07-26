namespace Org.Ktu.Isk.P175B602.Autonuoma.Models.Grojarastis;

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

/// <summary>
/// Pasirinktinis validacijos atributas, tikrinantis, ar data nėra ateityje.
/// Naudojamas ant DateTime laukų, kuriems ateities datos yra neleidžiamos.
/// </summary>
public class NebusAteityjeAttribute : ValidationAttribute
{
    /// <summary>
    /// Tikrina, ar pateikta data nėra ateityje.
    /// Jei data didesnė už dabartinį laiką – grąžinama klaida.
    /// Jei data tinkama arba reikšmė nėra DateTime tipo – validacija laikoma sėkminga.
    /// </summary>
    /// <param name="value">Tikrinama lauko reikšmė.</param>
    /// <param name="context">Validacijos kontekstas (objektas, kuriame yra laukas).</param>
    /// <returns>ValidationResult su klaidos žinute arba ValidationResult.Success.</returns>
    protected override ValidationResult IsValid(object value, ValidationContext context)
    {
        if (value is DateTime date && date > DateTime.Now)
            return new ValidationResult("Data negali būti ateityje");
        return ValidationResult.Success;
    }
}

/// <summary>
/// Modelis, naudojamas grojaraščių sąrašo rodymui (List vaizdas).
/// Talpina tik tuos laukus, kurie reikalingi lentelės eilutei atvaizduoti.
/// </summary>
public class GrojarastisL
{
    /// <summary>Unikalus grojaraščio identifikatorius duomenų bazėje (pirminis raktas).</summary>
    public int Id { get; set; }

    /// <summary>Grojaraščio pavadinimas.</summary>
    public string Pavadinimas { get; set; }

    /// <summary>Grojaraščio sukūrimo arba atnaujinimo data.</summary>
    public DateTime Data { get; set; }

    /// <summary>Grojaraštį sukūrusio vartotojo vardas (rodymui sąraše).</summary>
    public string Vartotojas { get; set; }

    /// <summary>Bendras dainų skaičius grojaraštyje.</summary>
    public int DainuSkaicius { get; set; }

    /// <summary>Grojaraščio matomumas (pvz., "Viešas" arba "Privatus").</summary>
    public string Matomumas { get; set; }
}

/// <summary>
/// Sudėtinis modelis, naudojamas grojaraščio kūrimo (Create) ir redagavimo (Edit) formose.
/// Apima pagrindinį grojaraščio modelį, su juo susietų dainų sąrašą ir papildomus išskleidžiamuosius sąrašus.
/// </summary>
public class GrojarastisCE
{
    /// <summary>
    /// Grojaraščio duomenų modelis su validacijos taisyklėmis.
    /// Naudojamas formos laukams surišti ir validuoti.
    /// </summary>
    public class GrojarastisM
    {
        /// <summary>Unikalus grojaraščio identifikatorius (pirminis raktas). Naujo įrašo atveju – 0.</summary>
        public int Id { get; set; }

        /// <summary>Grojaraščio pavadinimas. Privalomas laukas.</summary>
        [Required]
        public string Pavadinimas { get; set; }

        /// <summary>
        /// Grojaraščio sukūrimo data. Privalomas laukas.
        /// Negali būti ateityje (tikrina NebusAteityjeAttribute).
        /// </summary>
        [Required]
        [NebusAteityje]
        public DateTime Sukurimo_Data { get; set; }

        /// <summary>
        /// Paskutinio grojaraščio atnaujinimo data. Privalomas laukas.
        /// Negali būti ateityje (tikrina NebusAteityjeAttribute).
        /// </summary>
        [Required]
        [NebusAteityje]
        public DateTime Atnaujinimo_Data { get; set; }

        /// <summary>
        /// Grojaraščio matomumas: true – viešas, false – privatus.
        /// Numatytoji reikšmė – false (privatus).
        /// </summary>
        public bool Matomumas { get; set; }

        /// <summary>Trumpas grojaraščio aprašymas. Neprivalomas laukas.</summary>
        public string Trumpas_aprasymas { get; set; }

        /// <summary>Viršelio nuotraukos URL arba failo kelias. Neprivalomas laukas.</summary>
        public string Virselio_nuotrauka { get; set; }

        /// <summary>
        /// Užsienio raktas (FK) į vartotojo įrašą – nurodo, kuriam vartotojui priklauso grojaraštis.
        /// Privalomas laukas.
        /// </summary>
        [Required]
        public int Fk_Vartotojas { get; set; }

        /// <summary>
        /// Sekėjų skaičius. Negali būti neigiamas.
        /// Numatytoji reikšmė – 0.
        /// </summary>
        [Range(0, int.MaxValue, ErrorMessage = "Reikšmė negali būti neigiama")]
        public int Sekeju_skaicius { get; set; }

        /// <summary>
        /// Bendra visų grojaraštyje esančių dainų trukmė sekundėmis. Negali būti neigiama.
        /// Numatytoji reikšmė – 0.
        /// </summary>
        [Range(0, int.MaxValue, ErrorMessage = "Reikšmė negali būti neigiama")]
        public int Bendra_trukme { get; set; }

        /// <summary>
        /// Dainų skaičius grojaraštyje. Negali būti neigiamas.
        /// Numatytoji reikšmė – 0.
        /// </summary>
        [Range(0, int.MaxValue, ErrorMessage = "Reikšmė negali būti neigiama")]
        public int Dainu_skaicius { get; set; }
    }

    /// <summary>
    /// Modelis, reprezentuojantis vieną dainą grojaraštyje (ryšio tarp grojaraščio ir dainos įrašas).
    /// Atitinka tarpinę lentelę duomenų bazėje.
    /// </summary>
    public class GrojarascioDainaM
    {
        /// <summary>Eilutės identifikatorius grojaraščio dainų sąraše (pirminis raktas tarpinėje lentelėje).</summary>
        public int InListId { get; set; }

        /// <summary>
        /// Užsienio raktas (FK) į dainos įrašą. Privalomas laukas.
        /// Nullable, kad formos validacija galėtų aptikti nepasirinktos dainos atvejį.
        /// </summary>
        [Required]
        public int? FkDaina { get; set; }

        /// <summary>
        /// Dainos eilės numeris grojaraštyje (nuo 1). Privalomas laukas.
        /// Turi būti teigiamas skaičius.
        /// </summary>
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Eilės numeris turi būti teigiamas")]
        public int EilesNr { get; set; }

        /// <summary>
        /// Data, kada daina buvo pridėta į grojaraštį. Privalomas laukas.
        /// Negali būti ateityje (tikrina NebusAteityjeAttribute).
        /// </summary>
        [Required]
        [NebusAteityje]
        public DateTime Pridejimo_data { get; set; }
    }

    /// <summary>
    /// Pagalbinis modelis, talpinantis išskleidžiamuosius sąrašus (dropdowns) formai.
    /// Užpildomas kontroleryje prieš perduodant modelį į vaizdą.
    /// </summary>
    public class ListsM
    {
        /// <summary>Vartotojų sąrašas išskleidžiamajam meniu (reikšmė – ID, tekstas – vardas).</summary>
        public IList<SelectListItem> Vartotojai { get; set; }

        /// <summary>Dainų sąrašas išskleidžiamajam meniu (reikšmė – ID, tekstas – pavadinimas).</summary>
        public IList<SelectListItem> Dainos { get; set; }
    }

    /// <summary>
    /// Pagrindinis grojaraščio duomenų modelis. Inicializuojamas tuščiu objektu, kad forma veiktų be null klaidų.
    /// </summary>
    public GrojarastisM Grojarastis { get; set; } = new GrojarastisM();

    /// <summary>
    /// Grojaraštyje esančių dainų sąrašas. Kiekvienas elementas – atskira daina su eilės numeriu ir pridėjimo data.
    /// Inicializuojamas tuščiu sąrašu, kad galima būtų iteruoti be null patikrinimo.
    /// </summary>
    public IList<GrojarascioDainaM> Dainos { get; set; } = new List<GrojarascioDainaM>();

    /// <summary>
    /// Išskleidžiamųjų sąrašų konteineris. Užpildomas kontroleryje GET užklausos metu.
    /// </summary>
    public ListsM Lists { get; set; } = new ListsM();
}