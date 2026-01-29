using Microsoft.AspNetCore.SignalR;
using Microsoft.Net.Http.Headers;
namespace LocationAPI.Models;

public class LocationData
{
    public int id{get;set;}
    public string ?city {get;set;}
    public double ?lat {get;set;}
    public double ?lng {get;set;}
}