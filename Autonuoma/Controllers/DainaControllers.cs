namespace Org.Ktu.Isk.P175B602.Autonuoma.Controllers;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Org.Ktu.Isk.P175B602.Autonuoma.Repositories;
using Org.Ktu.Isk.P175B602.Autonuoma.Models;

public class DainaController : ControllerBase
{
	// Rodo visų dainų sąrašą
	[HttpGet]
	public ActionResult Index()
	{
		return View(DainaRepo.List());
	}

	// Atidaro tuščią dainos kūrimo formą
	[HttpGet]
	public ActionResult Create()
	{
		var daina = new Daina();
		PopulateLists();
		return View(daina);
	}

	// Išsaugo naują dainą jei validacija sėkminga
	[HttpPost]
	public ActionResult Create(Daina daina)
	{
		if (ModelState.IsValid)
		{
			DainaRepo.Insert(daina);
			return RedirectToAction("Index");
		}

		PopulateLists();
		return View(daina);
	}

	// Atidaro dainos redagavimo formą su esamais duomenimis
	[HttpGet]
	public ActionResult Edit(int id)
	{
		var daina = DainaRepo.Find(id);
		PopulateLists();
		return View(daina);
	}

	// Išsaugo pakeistus dainos duomenis jei validacija sėkminga
	[HttpPost]
	public ActionResult Edit(int id, Daina daina)
	{
		if (ModelState.IsValid)
		{
			DainaRepo.Update(daina);
			return RedirectToAction("Index");
		}

		PopulateLists();
		return View(daina);
	}

	// Atidaro dainos šalinimo patvirtinimo puslapį
	[HttpGet]
	public ActionResult Delete(int id)
	{
		var daina = DainaRepo.Find(id);
		return View(daina);
	}

	// Ištrina dainą; jei DB neleidžia (pvz. yra priklausomų įrašų), rodo klaidos pranešimą
	[HttpPost]
	public ActionResult DeleteConfirm(int id)
	{
		try
		{
			DainaRepo.Delete(id);
			return RedirectToAction("Index");
		}
		catch (MySql.Data.MySqlClient.MySqlException)
		{
			ViewData["deletionNotPermitted"] = true;
			var daina = DainaRepo.Find(id);
			return View("Delete", daina);
		}
	}

	// Užpildo atlikėjų ir albumų pasirinkimo sąrašus formoms
	private void PopulateLists()
	{
		var atlikejai = AtlikejasRepo.List();
		ViewBag.Atlikejai = atlikejai.Select(a => new SelectListItem {
			Text = a.SceninisVardas,
			Value = a.Id.ToString()
		}).ToList();

		var albumai = AlbumasRepo.List();
		ViewBag.Albumai = albumai.Select(a => new SelectListItem {
			Text = a.Pavadinimas,
			Value = a.Id.ToString()
		}).ToList();
	}
}