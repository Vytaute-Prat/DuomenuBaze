namespace Org.Ktu.Isk.P175B602.Autonuoma.Controllers;

using Microsoft.AspNetCore.Mvc;
using Org.Ktu.Isk.P175B602.Autonuoma.Repositories;
using Org.Ktu.Isk.P175B602.Autonuoma.Models;

public class MokejimasController : ControllerBase
{
	// Rodo visų mokėjimų sąrašą
	[HttpGet]
	public ActionResult Index()
	{
		var mokejimai = MokejimasRepo.List();
		return View(mokejimai);
	}

	// Atidaro tuščią mokėjimo kūrimo formą
	[HttpGet]
	public ActionResult Create()
	{
		var mokejimas = new Mokejimas();
		return View(mokejimas);
	}

	// Išsaugo naują mokėjimą jei validacija sėkminga
	[HttpPost]
	public ActionResult Create(Mokejimas mokejimas)
	{
		if (ModelState.IsValid)
		{
			MokejimasRepo.Insert(mokejimas);
			return RedirectToAction("Index");
		}

		return View(mokejimas);
	}

	// Atidaro mokėjimo redagavimo formą su esamais duomenimis
	[HttpGet]
	public ActionResult Edit(int id)
	{
		var mokejimas = MokejimasRepo.Find(id);
		return View(mokejimas);
	}

	// Išsaugo pakeistus mokėjimo duomenis jei validacija sėkminga
	[HttpPost]
	public ActionResult Edit(int id, Mokejimas mokejimas)
	{
		if (ModelState.IsValid)
		{
			MokejimasRepo.Update(mokejimas);
			return RedirectToAction("Index");
		}

		return View(mokejimas);
	}

	// Atidaro mokėjimo šalinimo patvirtinimo puslapį
	[HttpGet]
	public ActionResult Delete(int id)
	{
		var mokejimas = MokejimasRepo.Find(id);
		return View(mokejimas);
	}

	// Ištrina mokėjimą; jei DB neleidžia (pvz. yra priklausomų įrašų), rodo klaidos pranešimą
	[HttpPost]
	public ActionResult DeleteConfirm(int id)
	{
		try
		{
			MokejimasRepo.Delete(id);
			return RedirectToAction("Index");
		}
		catch (MySql.Data.MySqlClient.MySqlException)
		{
			ViewData["deletionNotPermitted"] = true;
			var mokejimas = MokejimasRepo.Find(id);
			return View("Delete", mokejimas);
		}
	}
}