
using Microsoft.AspNetCore.Mvc;
using MvcMovie.Data;
using MvcMovie.Models;

namespace MvcMovie.Controllers;

public class MovieController: Controller
{
    private MvcMovieContext _context;

    public MovieController(MvcMovieContext context)
    {
        _context=context;
    }
    public IActionResult Index()
    {
        List<Movie> movies = _context.Movies.ToList();
        return View(movies);
    }
    public IActionResult Create()
    {
        return View();
    }
    [HttpPost]
    public IActionResult Create(Movie movie)
    {
        _context.Add(new Movie{
            Title=movie.Title,
            ReleaseDate=movie.ReleaseDate,
            Genre=movie.Genre,
            price=movie.price
        });
        _context.SaveChanges();
        List<Movie> movies = _context.Movies.ToList();
        return View("Index",movies);
    }

    public IActionResult Edit(int id)
    {
        Movie _movie = _context.Movies.Find(id);
        return View(_movie);
    }

    [HttpPost]
    public IActionResult Edit(int Id, Movie movie)
    {
        Movie _movie = _context.Movies.Find(Id);
        _movie.Title=movie.Title;
        _movie.ReleaseDate=movie.ReleaseDate;
        _movie.Genre=movie.Genre;
        _movie.price=movie.price;
        _context.SaveChanges();
        List<Movie> movies = _context.Movies.ToList();
        return View("Index",movies);
    }
    public IActionResult Delete(int id)
    {
        _context.Movies.Remove(_context.Movies.Find(id));
        _context.SaveChanges();
        List<Movie> movies = _context.Movies.ToList();
        return View("Index",movies);
    }
    public IActionResult Details(int id)
    {
        Movie _movie = _context.Movies.Find(id);
        return View("Details",_movie);
    }
}