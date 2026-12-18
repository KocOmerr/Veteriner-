using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeterinerUygulamasi.Models;
using VeterinerUygulamasi.Servisler;
using VeterinerUygulamasi.Data;
using System.Security.Claims;
namespace VeterinerUygulamasi.Areas.Veteriner.Controllers;
[Area("Veteriner"),Authorize(Roles="Veteriner")] public class HomeController:Controller {public IActionResult Index()=>RedirectToAction("Index","Randevu",new{area=""});}