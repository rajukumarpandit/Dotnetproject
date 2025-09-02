using Microsoft.AspNetCore.Mvc;
using Resume.Data;
using Resume.Models;

namespace Resume.Controllers;
public class ResumeController : Controller
{
    private ResumeContext _context;
    public ResumeController(ResumeContext context)
    {
        _context=context;
    }
    public IActionResult Index()
    {
        return View();
    }
    public IActionResult Login()
    {
        return View();
    }
    [HttpPost]
    public IActionResult Index(User user)
    {
        _context.Add(new User{
            Name=user.Name,
            Email=user.Email,
            Password=user.Password
            });
        _context.SaveChanges();
        return View("Login");
    }

    [HttpPost]
    public IActionResult Login(User user)
    {
        List<User> _user=_context.User.Where(u=>u.Email==user.Email).ToList();
        
        if(_user.Count>0)
            if(_user[0].Password==user.Password)
            {
                return View("Dashboard");
            }
            else            
            {
               return View("Login");
            }
        else
        {
            return View("Login");
        }
    }
}