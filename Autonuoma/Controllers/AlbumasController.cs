namespace Org.Ktu.Isk.P175B602.Autonuoma.Controllers;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Org.Ktu.Isk.P175B602.Autonuoma.Repositories;
using Org.Ktu.Isk.P175B602.Autonuoma.Models;

public class AlbumasController : ControllerBase
{
	// Rodo visų albumų sąrašą
	[HttpGet]
	public ActionResult Index()
	{
		return View(AlbumasRepo.List());
	}

	// Atidaro tuščią albumo kūrimo formą
	[HttpGet]
	public ActionResult Create()
	{
		var albumas = new Albumas();
		PopulateLists();
		return View(albumas);
	}

	// Išsaugo naują albumą jei validacija sėkminga
	[HttpPost]
	public ActionResult Create(Albumas albumas)
	{
		if (ModelState.IsValid)
		{
			AlbumasRepo.Insert(albumas);
			return RedirectToAction("Index");
		}

		PopulateLists();
		return View(albumas);
	}

	// Atidaro albumo redagavimo formą su esamais duomenimis
	[HttpGet]
	public ActionResult Edit(int id)
	{
		var albumas = AlbumasRepo.Find(id);
		PopulateLists();
		return View(albumas);
	}

	// Išsaugo pakeistus albumo duomenis jei validacija sėkminga
	[HttpPost]
	public ActionResult Edit(int id, Albumas albumas)
	{
		if (ModelState.IsValid)
		{
			AlbumasRepo.Update(albumas);
			return RedirectToAction("Index");
		}

		PopulateLists();
		return View(albumas);
	}

	// Atidaro albumo šalinimo patvirtinimo puslapį
	[HttpGet]
	public ActionResult Delete(int id)
	{
		var albumas = AlbumasRepo.Find(id);
		return View(albumas);
	}

	// Ištrina albumą; jei DB neleidžia (pvz. yra priklausomų įrašų), rodo klaidos pranešimą
	[HttpPost]
	public ActionResult DeleteConfirm(int id)
	{
		try
		{
			AlbumasRepo.Delete(id);
			return RedirectToAction("Index");
		}
		catch (MySql.Data.MySqlClient.MySqlException)
		{
			ViewData["deletionNotPermitted"] = true;
			var albumas = AlbumasRepo.Find(id);
			return View("Delete", albumas);
		}
	}

	// Užpildo atlikėjų pasirinkimo sąrašą formoms
	private void PopulateLists()
	{
		var atlikejai = AtlikejasRepo.List();
		ViewBag.Atlikejai = atlikejai.Select(a => new SelectListItem {
			Text = a.SceninisVardas,
			Value = a.Id.ToString()
		}).ToList();
	}
}