using FilesWeb.Models;
using JwtAuth.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace FilesWeb.Controllers
{
    public class HomeController(ILogger<HomeController> logger) : Controller
    {
        private readonly ILogger<HomeController> _logger = logger;

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpGet("")]
        [HttpGet("Home/Index")]
        [HttpGet("Files")]
        [HttpGet("Files/Index")]
        public IActionResult Index(int page = 1, int pageSize = 10)
        {
            var uploadPath = new DirectoryInfo(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads"));
            if (!uploadPath.Exists)
                Directory.CreateDirectory(uploadPath.FullName);

            var allFiles = uploadPath.GetFiles()
                .Select(f => new FileItem
                {
                    Name = f.Name,
                    CreationTime = f.CreationTime,
                    Length = f.Length
                })
                .OrderByDescending(f => f.CreationTime)
                .ToList();

            var totalFiles = allFiles.Count;
            var totalPages = (int)Math.Ceiling(totalFiles / (double)pageSize);

            var pagedFiles = allFiles.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            ViewBag.TotalPages = totalPages;
            ViewBag.CurrentPage = page;

            return View(pagedFiles);
        }


        [HttpPost("Files/UploadFile")]
        public async Task<IActionResult> UploadFile(List<IFormFile> files)
        {
            if (files == null || files.Count == 0)
                return RedirectToAction("Index");

            var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            var uploadedCount = 0;
            foreach (var file in files)
            {
                if (file == null || file.Length == 0)
                    continue;

                var fileName = Path.GetFileName(file.FileName);
                if (string.IsNullOrWhiteSpace(fileName))
                    continue;

                var filePath = Path.Combine(uploadPath, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                uploadedCount++;
            }

            if (uploadedCount > 0)
                TempData["Message"] = $"上传成功，共 {uploadedCount} 个文件";

            return RedirectToAction("Index");
        }

        [HttpGet("Files/DownloadFile")]
        public IActionResult DownloadFile(string filename)
        {
            var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            var filePath = Path.Combine(uploadPath, filename);
            if (!System.IO.File.Exists(filePath))
                return NotFound();

            var contentType = "application/octet-stream";
            return PhysicalFile(filePath, contentType, filename);
        }
        [HttpGet("Files/DeleteFile")]
        public IActionResult DeleteFile(string filename)
        {
            var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            var filePath = Path.Combine(uploadPath, filename);
            if (System.IO.File.Exists(filePath))
                System.IO.File.Delete(filePath);

            TempData["Message"] = "文件已删除";
            return RedirectToAction("Index");
        }
    }
}
