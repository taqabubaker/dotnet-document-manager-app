using System;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Configuration;
using DocumentManagerApp.Data;
using DocumentManagerApp.Models;
using Microsoft.EntityFrameworkCore;

namespace DocumentManagerApp.Controllers;

[Authorize]
public class DocumentsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;

    public DocumentsController(ApplicationDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null) return Unauthorized();

        var documents = await _context.Documents
            .Where(d => d.UserId == userId)
            .OrderByDescending(d => d.UploadDate)
            .ToListAsync();

        return View(documents);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null) return Unauthorized();

        if (file == null || file.Length == 0)
        {
            TempData["ErrorMessage"] = "Please select a file to upload.";
            return RedirectToAction(nameof(Index));
        }

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        var restrictedExtensions = new[] { ".exe", ".bat", ".cmd", ".ps1", ".vbs", ".sh", ".dll", ".js", ".scr", ".msi" };
        if (string.IsNullOrEmpty(ext) || restrictedExtensions.Contains(ext))
        {
            TempData["ErrorMessage"] = "This file type is not allowed.";
            return RedirectToAction(nameof(Index));
        }

        var uploadPath = _configuration.GetValue<string>("UploadSettings:UploadPath") ?? "Uploads";
        var absolutePath = Path.GetFullPath(uploadPath);

        if (!Directory.Exists(absolutePath))
        {
            Directory.CreateDirectory(absolutePath);
        }

        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
        var filePath = Path.Combine(absolutePath, fileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        var document = new Document
        {
            OriginalName = file.FileName,
            FileName = fileName,
            UserId = userId,
            UploadDate = DateTime.UtcNow
        };

        _context.Documents.Add(document);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Download(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var document = await _context.Documents.FirstOrDefaultAsync(d => d.Id == id && d.UserId == userId);

        if (document == null) return NotFound();

        var uploadPath = _configuration.GetValue<string>("UploadSettings:UploadPath") ?? "Uploads";
        var filePath = Path.Combine(Path.GetFullPath(uploadPath), document.FileName);

        if (!System.IO.File.Exists(filePath)) return NotFound();

        return PhysicalFile(filePath, "application/octet-stream", document.OriginalName);
    }

    public async Task<IActionResult> ViewDocument(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var document = await _context.Documents.FirstOrDefaultAsync(d => d.Id == id && d.UserId == userId);

        if (document == null) return NotFound();

        var uploadPath = _configuration.GetValue<string>("UploadSettings:UploadPath") ?? "Uploads";
        var filePath = Path.Combine(Path.GetFullPath(uploadPath), document.FileName);

        if (!System.IO.File.Exists(filePath)) return NotFound();

        var provider = new FileExtensionContentTypeProvider();
        if (!provider.TryGetContentType(document.OriginalName, out var contentType))
        {
            contentType = "application/octet-stream";
        }

        return PhysicalFile(filePath, contentType);
    }
}
