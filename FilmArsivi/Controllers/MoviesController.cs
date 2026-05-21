using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FilmArsivi.Data;
using FilmArsivi.Models;

namespace FilmArsivi.Controllers;

public class MoviesController : Controller
{
    private readonly AppDbContext _context;

    private readonly IWebHostEnvironment _env;

    
    public MoviesController(AppDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    public async Task<IActionResult> Index()
    {
        var filmler = await _context.Movies
                                    .OrderByDescending(m => m.ReleaseYear)
                                    .ToListAsync();
        return View(filmler);
    }

    
    public async Task<IActionResult> Favorites()
    {
        
        var favoriler = await _context.Movies
                                      .Where(m => m.IsFavorite)
                                      .OrderByDescending(m => m.ReleaseYear)
                                      .ToListAsync();
        return View(favoriler);
    }

    
    [HttpPost]
    public async Task<IActionResult> ToggleFavorite(int id)
    {
        
        var film = await _context.Movies.FindAsync(id);

        if (film == null)
        {
            return NotFound();
        }

        
        film.IsFavorite = !film.IsFavorite;

        
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    
    public IActionResult Create()
    {
        return View();
    }

    
    [HttpPost]
    [ValidateAntiForgeryToken] 
    public async Task<IActionResult> Create(Movie film)
    {
        
        if (film.ImageUpload != null && film.ImageUpload.Length > 0)
        {
            
            var izinliUzantilar = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var uzanti = Path.GetExtension(film.ImageUpload.FileName).ToLowerInvariant();

            if (!izinliUzantilar.Contains(uzanti))
            {
               
                ModelState.AddModelError("ImageUpload", "Sadece .jpg, .jpeg, .png veya .webp uzantılı dosyalar yüklenebilir.");
                return View(film);
            }

            
            var dosyaAdi = Guid.NewGuid().ToString() + uzanti;

            var klasorYolu = Path.Combine(_env.WebRootPath, "images");

            if (!Directory.Exists(klasorYolu))
            {
                Directory.CreateDirectory(klasorYolu);
            }

            var tamYol = Path.Combine(klasorYolu, dosyaAdi);

            using (var stream = new FileStream(tamYol, FileMode.Create))
            {
                await film.ImageUpload.CopyToAsync(stream);
            }

            film.PosterImagePath = dosyaAdi;
        }

        
        if (ModelState.IsValid)
        {
            _context.Movies.Add(film);
            await _context.SaveChangesAsync();

            TempData["Mesaj"] = $"'{film.Title}' başarıyla eklendi!";

            
            return RedirectToAction(nameof(Index));
        }

        
        return View(film);
    }

  
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var film = await _context.Movies.FindAsync(id);

        if (film == null)
        {
            return NotFound();
        }

        
        return View(film);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Movie film)
    {
        if (id != film.Id)
        {
            return NotFound();
        }

        
        if (film.ImageUpload != null && film.ImageUpload.Length > 0)
        {
            var izinliUzantilar = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var uzanti = Path.GetExtension(film.ImageUpload.FileName).ToLowerInvariant();

            if (!izinliUzantilar.Contains(uzanti))
            {
                ModelState.AddModelError("ImageUpload", "Sadece .jpg, .jpeg, .png veya .webp uzantılı dosyalar yüklenebilir.");
                return View(film);
            }

            if (!string.IsNullOrEmpty(film.PosterImagePath))
            {
                var eskiDosyaYolu = Path.Combine(_env.WebRootPath, "images", film.PosterImagePath);
                if (System.IO.File.Exists(eskiDosyaYolu))
                {
                    System.IO.File.Delete(eskiDosyaYolu);
                }
            }

            var yeniDosyaAdi = Guid.NewGuid().ToString() + uzanti;
            var klasorYolu = Path.Combine(_env.WebRootPath, "images");

            if (!Directory.Exists(klasorYolu))
            {
                Directory.CreateDirectory(klasorYolu);
            }

            var tamYol = Path.Combine(klasorYolu, yeniDosyaAdi);
            using (var stream = new FileStream(tamYol, FileMode.Create))
            {
                await film.ImageUpload.CopyToAsync(stream);
            }

            film.PosterImagePath = yeniDosyaAdi;
        }

        if (ModelState.IsValid)
        {
            
            _context.Movies.Update(film);
            await _context.SaveChangesAsync();

            TempData["Mesaj"] = $"'{film.Title}' başarıyla güncellendi!";
            return RedirectToAction(nameof(Index));
        }

        return View(film);
    }

    
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var film = await _context.Movies.FirstOrDefaultAsync(m => m.Id == id);

        if (film == null)
        {
            return NotFound();
        }

        return View(film);
    }

    
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var film = await _context.Movies.FindAsync(id);

        if (film == null)
        {
            return NotFound();
        }

        
        if (!string.IsNullOrEmpty(film.PosterImagePath))
        {
            var dosyaYolu = Path.Combine(_env.WebRootPath, "images", film.PosterImagePath);
            if (System.IO.File.Exists(dosyaYolu))
            {
                System.IO.File.Delete(dosyaYolu);
            }
        }

        
        _context.Movies.Remove(film);
        await _context.SaveChangesAsync();

        TempData["Mesaj"] = $"'{film.Title}' silindi.";
        return RedirectToAction(nameof(Index));
    }
}
