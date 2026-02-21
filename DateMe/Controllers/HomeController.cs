using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DateMe.Models;

namespace DateMe.Controllers;

public class HomeController : Controller
{
    private readonly DatingApplicationContext _context;

    public HomeController(DatingApplicationContext temp)
    {
        _context = temp;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public IActionResult DatingApplication()
    {
        ViewBag.Majors = _context.Majors.OrderBy(m => m.MajorName).ToList();
        return View(new Application());
    }

    [HttpPost]
    public IActionResult DatingApplication(Application response)
    {
        ViewBag.Majors = _context.Majors.OrderBy(m => m.MajorName).ToList();

        // If anything is missing (including MajorID=0), show form errors
        if (!ModelState.IsValid)
        {
            return View(response);
        }

        // Save only if not creeper/stalker
        if (response.CreeperStalker == false)
        {
            _context.Applications.Add(response);
            _context.SaveChanges();
        }

        // Always show confirmation page (your if/else message)
        return View("Confirmation", response);
    }

    public IActionResult WaitList()
    {
        var applications = _context.Applications
            .Include(a => a.Major)
            .Where(a => a.CreeperStalker == false)
            .OrderBy(a => a.LastName)
            .ToList();

        return View(applications);
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var recordToEdit = _context.Applications
            .Single(x => x.ApplicationID == id);
        ViewBag.Majors = _context.Majors.OrderBy(m => m.MajorName).ToList();
        return View("DatingApplication", recordToEdit);
    }

    [HttpPost]
    public IActionResult Edit(Application updatedInfo)
    {
        _context.Update(updatedInfo);
        _context.SaveChanges();
        return RedirectToAction("WaitList");
    }

    [HttpGet]
    public IActionResult Delete(int id)
    {
        var recordToDelete = _context.Applications
            .Single(x => x.ApplicationID == id);
        return View(recordToDelete);
    }

    [HttpPost]
    public IActionResult Delete(Application application)
    {
        _context.Applications.Remove(application);
        _context.SaveChanges();
        
        return RedirectToAction("WaitList");
    }
}