using GestaoMercado.Data;
using GestaoMercado.Models;
using Microsoft.AspNetCore.Mvc;

namespace GestaoMercado.Controllers;

public class CategoriasController : Controller
{
    private AppDbContext _context;
    public CategoriasController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var categorias = _context.Categorias.ToList();
        return View(categorias);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Categoria categoria)
    {

        _context.Categorias.Add(categoria);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }


    public IActionResult Edit(int id)
    {
        var categoria = _context.Categorias.Find(id);
        return View(categoria);
    }
    [HttpPost]
    public IActionResult Edit(Categoria categoria)
    {
        _context.Categorias.Update(categoria);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }



    public IActionResult Delete(int id)
    {
        var categoria = _context.Categorias.Find(id);
        if (categoria == null) return NotFound();

        return View(categoria);
    }


    [HttpPost]
    public IActionResult Delete(Categoria categoria)
    {
        var categoriaDb = _context.Categorias.Find(categoria.Id);
        if (categoriaDb == null) return NotFound();

        _context.Categorias.Remove(categoriaDb);
        _context.SaveChanges();

        return RedirectToAction("Index");
    }
}
