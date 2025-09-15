using Microsoft.AspNetCore.Mvc;
using Flores_WebApp1.Data;
using Flores_WebApp1.Models;


namespace Flores_WebApp1.Controllers
{
	public class GatePassController : Controller
	{
		private readonly ApplicationDbContext _db;
		public GatePassController(ApplicationDbContext db)
		{
			_db = db;
		}

		public IActionResult Index()
		{
			return View();
		}

	}

}