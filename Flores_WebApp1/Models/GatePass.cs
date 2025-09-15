using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Flores_WebApp1.Models
{
	public class GatePass
	{
		[Key]
		public string AppSchlYr { get; set; }
		[Required, MaxLength(25)]
		public string name { get; set; } = "";
		[Required, MaxLength(25)]

		public string addr { get; set; } = "";

		public string data { get; set; } = "";
		public string? Firstname { get; set; } //non-nullable
		public string? Course { get; set; } //non-nullable
		public string Email { get; set; } //null
		[Display(Name = "Date Created")]
		public DateTime DateCreated { get; set; } = DateTime.Now;
	}
}