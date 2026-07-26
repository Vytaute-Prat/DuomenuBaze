namespace Org.Ktu.Isk.P175B602.Autonuoma.Controllers;

using Microsoft.AspNetCore.Mvc;
using Org.Ktu.Isk.P175B602.Autonuoma.Repositories;
using Org.Ktu.Isk.P175B602.Autonuoma.Models;

public class AtlikejasController : ControllerBase
{
	// Rodo visų atlikėjų sąrašą
	[HttpGet]
	public ActionResult Index()
	{
		return View(AtlikejasRepo.List());
	}

	// Atidaro tuščią atlikėjo kūrimo formą
	[HttpGet]
	public ActionResult Create()
	{
		var atlikejas = new Atlikejas();
		return View(atlikejas);
	}

	// Išsaugo naują atlikėją jei validacija sėkminga
	[HttpPost]
	public ActionResult Create(Atlikejas atlikejas)
	{
		// Tikrinama ar toks ID jau egzistuoja DB
		var match = AtlikejasRepo.Find(atlikejas.Id.ToString());
		if (match != null)
			ModelState.AddModelError("id", "Toks įrašas jau egzistuoja.");

		if (ModelState.IsValid)
		{
			AtlikejasRepo.Insert(atlikejas);
			return RedirectToAction("Index");
		}

		return View(atlikejas);
	}

	// Atidaro atlikėjo redagavimo formą su esamais duomenimis
	[HttpGet]
	public ActionResult Edit(string id)
	{
		return View(AtlikejasRepo.Find(id));
	}

	// Išsaugo pakeistus atlikėjo duomenis jei validacija sėkminga
	[HttpPost]
	public ActionResult Edit(string id, Atlikejas atlikejas)
	{
		if (ModelState.IsValid)
		{
			AtlikejasRepo.Update(atlikejas);
			return RedirectToAction("Index");
		}

		return View(atlikejas);
	}

	// Atidaro atlikėjo šalinimo patvirtinimo puslapį
	[HttpGet]
	public ActionResult Delete(string id)
	{
		var atlikejas = AtlikejasRepo.Find(id);
		return View(atlikejas);
	}

	// Ištrina atlikėją; jei DB neleidžia (pvz. yra priklausomų įrašų), rodo klaidos pranešimą
	[HttpPost]
	public ActionResult DeleteConfirm(string id)
	{
		try
		{
			AtlikejasRepo.Delete(id);
			return RedirectToAction("Index");
		}
		catch (MySql.Data.MySqlClient.MySqlException)
		{
			ViewData["deletionNotPermitted"] = true;
			var atlikejas = AtlikejasRepo.Find(id);
			return View("Delete", atlikejas);
		}
	}
}