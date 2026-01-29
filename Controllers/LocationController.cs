using LocationAPI.Data;
using LocationAPI.Models;
namespace LocationAPI.Controllers;

using System.ComponentModel.DataAnnotations;
using System.Data.Common;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
using SQLitePCL;

[ApiController]
[Route("api/location")]
public class LocationController : ControllerBase
{
   private readonly ApiDbContext _context;

   public LocationController (ApiDbContext context)
    {
        _context = context;
    } 
        
    


[HttpGet]

public IActionResult GetLocation(string city)
{
   var result =  _context.Locations.FirstOrDefault( l => l.city == city);
  if (result == null)
        {
            return NotFound();
        }
        else
        {
            return Ok(result);
        }
}


}
