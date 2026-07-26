namespace Org.Ktu.Isk.P175B602.Autonuoma.Controllers;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Org.Ktu.Isk.P175B602.Autonuoma.Repositories;
using Org.Ktu.Isk.P175B602.Autonuoma.Models.Grojarastis;

public class GrojarastisController : ControllerBase
{
	// Rodo visų grojaraščių sąrašą
	[HttpGet]
	public ActionResult Index() => View(GrojarastisRepo.ListGrojarastis());

	// Atidaro tuščią grojaraščio kūrimo formą su šiandienos datomis
	[HttpGet]
	public ActionResult Create()
	{
		var grojCE = new GrojarastisCE();
		grojCE.Grojarastis.Sukurimo_Data = DateTime.Now;
		grojCE.Grojarastis.Atnaujinimo_Data = DateTime.Now;
		PopulateLists(grojCE);
		return View(grojCE);
	}

	[HttpPost]
	public ActionResult Create(int? save, int? add, int? remove, GrojarastisCE grojCE)
	{
		// Prideda naują tuščią dainą į sąrašą
		if (add != null) {
			grojCE.Dainos.Add(new GrojarastisCE.GrojarascioDainaM {
				InListId = grojCE.Dainos.Count > 0 ? grojCE.Dainos.Max(it => it.InListId) + 1 : 0,
				EilesNr = grojCE.Dainos.Count + 1,
				Pridejimo_data = DateTime.Now
			});
			ModelState.Clear();
			PopulateLists(grojCE);
			return View(grojCE);
		}

		// Pašalina pasirinktą dainą iš sąrašo pagal InListId
		if (remove != null) {
			grojCE.Dainos = grojCE.Dainos.Where(it => it.InListId != remove.Value).ToList();
			ModelState.Clear();
			PopulateLists(grojCE);
			return View(grojCE);
		}

		// Išsaugo naują grojaraštį ir visas jo dainas jei validacija sėkminga
		if (save != null && ModelState.IsValid) {
			int id = GrojarastisRepo.InsertGrojarastis(grojCE);
			foreach (var dVm in grojCE.Dainos) {
				if (dVm.Pridejimo_data == default)
					dVm.Pridejimo_data = DateTime.Now;
				GrojarastisRepo.InsertGrojarascioDaina(id, dVm);
			}
			return RedirectToAction("Index");
		}

		PopulateLists(grojCE);
		return View(grojCE);
	}

	// Atidaro grojaraščio redagavimo formą su esamais duomenimis ir dainomis
	[HttpGet]
	public ActionResult Edit(int id)
	{
		var grojCE = GrojarastisRepo.FindGrojarastisCE(id);
		grojCE.Dainos = GrojarastisRepo.ListGrojarascioDaina(id);
		PopulateLists(grojCE);
		return View(grojCE);
	}

	[HttpPost]
	public ActionResult Edit(int id, int? save, int? add, int? remove, GrojarastisCE grojCE)
	{
		// Prideda naują tuščią dainą į sąrašą
		if (add != null) {
			grojCE.Dainos.Add(new GrojarastisCE.GrojarascioDainaM {
				InListId = grojCE.Dainos.Count > 0 ? grojCE.Dainos.Max(it => it.InListId) + 1 : 0,
				EilesNr = grojCE.Dainos.Count + 1,
				Pridejimo_data = DateTime.Now
			});
			ModelState.Clear();
			PopulateLists(grojCE);
			return View(grojCE);
		}

		// Pašalina pasirinktą dainą iš sąrašo pagal InListId
		if (remove != null) {
			grojCE.Dainos = grojCE.Dainos.Where(it => it.InListId != remove.Value).ToList();
			ModelState.Clear();
			PopulateLists(grojCE);
			return View(grojCE);
		}

		// Atnaujina grojaraštį: išsaugo pagrindinius duomenis, ištrina senas dainas ir įrašo naujas
		if (save != null && ModelState.IsValid) {
			GrojarastisRepo.UpdateGrojarastis(grojCE);
			GrojarastisRepo.DeleteGrojarascioDainaForGrojarastis(grojCE.Grojarastis.Id);
			foreach (var dVm in grojCE.Dainos) {
				if (dVm.Pridejimo_data == default)
					dVm.Pridejimo_data = DateTime.Now;
				if (dVm.FkDaina == null || dVm.FkDaina == 0)
					continue;
				GrojarastisRepo.InsertGrojarascioDaina(grojCE.Grojarastis.Id, dVm);
			}
			return RedirectToAction("Index");
		}

		PopulateLists(grojCE);
		return View(grojCE);
	}

	// Atidaro grojaraščio šalinimo patvirtinimo puslapį
	[HttpGet]
	public ActionResult Delete(int id) => View(GrojarastisRepo.FindGrojarastisCE(id));

	// Ištrina grojaraštį kartu su visomis jo dainomis
	[HttpPost]
	public ActionResult DeleteConfirm(int id)
	{
		GrojarastisRepo.DeleteGrojarascioDainaForGrojarastis(id);
		GrojarastisRepo.DeleteGrojarastis(id);
		return RedirectToAction("Index");
	}

	// Užpildo vartotojų ir dainų pasirinkimo sąrašus formoms
	private void PopulateLists(GrojarastisCE grojCE)
	{
		grojCE.Lists.Vartotojai = VartotojasRepo.List().Select(it => new SelectListItem {
			Value = it.Id.ToString(), Text = it.vardasPavarde
		}).ToList();

		grojCE.Lists.Dainos = DainaRepo.List().Select(it => new SelectListItem {
			Value = it.Id.ToString(), Text = it.DainosTekstas
		}).ToList();
	}
}