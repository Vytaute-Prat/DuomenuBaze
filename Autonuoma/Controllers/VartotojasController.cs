namespace Org.Ktu.Isk.P175B602.Autonuoma.Controllers;

using Microsoft.AspNetCore.Mvc;
using Org.Ktu.Isk.P175B602.Autonuoma.Repositories;
using Org.Ktu.Isk.P175B602.Autonuoma.Models;

public class VartotojasController : ControllerBase
{
	// Rodo visų vartotojų sąrašą
	[HttpGet]
	public ActionResult Index()
	{
		return View(VartotojasRepo.List());
	}

	// Atidaro tuščią vartotojo kūrimo formą
	[HttpGet]
	public ActionResult Create()
	{
		var vartotojas = new Vartotojas();
		return View(vartotojas);
	}

	// Išsaugo naują vartotoją jei validacija sėkminga
	[HttpPost]
	public ActionResult Create(Vartotojas vartotojas)
	{
		// Tikrinama ar toks ID jau egzistuoja DB
		var match = VartotojasRepo.Find(vartotojas.Id.ToString());
		if (match != null)
			ModelState.AddModelError("id", "Toks įrašas jau egzistuoja.");

		if (ModelState.IsValid)
		{
			VartotojasRepo.Insert(vartotojas);
			return RedirectToAction("Index");
		}

		return View(vartotojas);
	}

	// Atidaro vartotojo redagavimo formą su esamais duomenimis
	[HttpGet]
	public ActionResult Edit(string id)
	{
		return View(VartotojasRepo.Find(id));
	}

	// Išsaugo pakeistus vartotojo duomenis jei validacija sėkminga
	[HttpPost]
	public ActionResult Edit(string id, Vartotojas vartotojas)
	{
		if (ModelState.IsValid)
		{
			VartotojasRepo.Update(vartotojas);
			return RedirectToAction("Index");
		}

		return View(vartotojas);
	}

	// Atidaro vartotojo šalinimo patvirtinimo puslapį
	[HttpGet]
	public ActionResult Delete(string id)
	{
		var vartotojas = VartotojasRepo.Find(id);
		return View(vartotojas);
	}

	// Ištrina vartotoją; jei DB neleidžia (pvz. yra priklausomų įrašų), rodo klaidos pranešimą
	[HttpPost]
	public ActionResult DeleteConfirm(string id)
	{
		try
		{
			VartotojasRepo.Delete(id);
			return RedirectToAction("Index");
		}
		catch (MySql.Data.MySqlClient.MySqlException)
		{
			ViewData["deletionNotPermitted"] = true;
			var vartotojas = VartotojasRepo.Find(id);
			return View("Delete", vartotojas);
		}
	}
}