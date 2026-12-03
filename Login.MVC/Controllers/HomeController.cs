using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Login.MVC.Models;

namespace Login.MVC.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult Register()
    {
        return View();
    }
}