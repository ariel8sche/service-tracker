using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceTracker.Contracts.DTOs.Services;
using ServiceTracker.Contracts.Interfaces;
using ServiceTracker.Domain.Constants;
using System;

namespace ServiceTracker.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = Roles.Admin)]
    public class ServicesController : Controller
    {
        private readonly IServiceService _serviceService;
        private readonly IWebHostEnvironment _hostingEnvironment;

        public ServicesController(IServiceService serviceService, IWebHostEnvironment hostingEnvironment)
        {
            _serviceService = serviceService;
            _hostingEnvironment = hostingEnvironment;
        }

        // =========================
        // INDEX
        // =========================
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }


        // =========================
        // CREATE - GET
        // =========================
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // =========================
        // CREATE - POST
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateServiceDto dto)
        {
            if (ModelState.IsValid)
            {
                string rutaPrincipal = _hostingEnvironment.WebRootPath;

                // Archivos enviados desde el form
                var archivos = HttpContext.Request.Form.Files;

                // Verificar que se haya seleccionado una imagen
                if (archivos.Count > 0)
                {
                    // Nombre único para la imagen
                    string nombreArchivo = Guid.NewGuid().ToString();

                    // Carpeta destino
                    var subidas = Path.Combine(
                        rutaPrincipal,
                        @"uploads/services");

                    // Crear carpeta si no existe
                    Directory.CreateDirectory(subidas);

                    // Extensión del archivo
                    var extension = Path.GetExtension(archivos[0].FileName);

                    // Ruta completa del archivo
                    using (var fileStreams = new FileStream(
                        Path.Combine(subidas, nombreArchivo + extension),
                        FileMode.Create))
                    {
                        await archivos[0].CopyToAsync(fileStreams);
                    }

                    // Guardar ruta en la propiedad string Image
                    dto.Image = @"/uploads/services/" + nombreArchivo + extension;
                    Console.WriteLine(dto.Image);
                    // Crear service
                    await _serviceService.CreateAsync(dto);

                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    ModelState.AddModelError("", "Debe seleccionar una imagen.");
                }
            }

            return View(dto);
        }

        // =========================
        // EDIT - GET
        // =========================
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var service = await _serviceService.GetByIdAsync(id);

                var dto = new UpdateServiceDto
                {
                    Id = service.Id,
                    Name = service.Name,
                    Image = service.Image
                };

                return View(dto);
            }
            catch (Exception)
            {
                return NotFound();
            }
        }

        // =========================
        // EDIT - POST
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UpdateServiceDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            try
            {
                string rutaPrincipal = _hostingEnvironment.WebRootPath;

                var archivos = HttpContext.Request.Form.Files;

                var serviceDesdeDb = await _serviceService.GetByIdAsync(dto.Id);
                
                // =========================
                // NUEVA IMAGEN
                // =========================
                if (archivos.Count > 0)
                {
                    string nombreArchivo = Guid.NewGuid().ToString();

                    var subidas = Path.Combine(rutaPrincipal, @"uploads/services");

                    Directory.CreateDirectory(subidas);

                    var extension = Path.GetExtension(archivos[0].FileName);

                    var rutaImagen = Path.Combine(rutaPrincipal, serviceDesdeDb.Image.TrimStart('/', '\\'));
                    Console.WriteLine(rutaImagen);
                    Console.WriteLine(System.IO.File.Exists(rutaImagen));
                    if (System.IO.File.Exists(rutaImagen))
                    {
                        System.IO.File.Delete(rutaImagen);
                    }

                    using (var fileStreams = new FileStream(
                        Path.Combine(subidas, nombreArchivo + extension),
                        FileMode.Create))
                    {
                        archivos[0].CopyTo(fileStreams);
                    }

                    // Guardar nuevo path
                    dto.Image = @"/uploads/services/" + nombreArchivo + extension;
                }

                await _serviceService.UpdateAsync(dto);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);

                return View(dto);
            }
        }

        // =========================
        // DELETE - POST
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _serviceService.DeleteAsync(id);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);

                return RedirectToAction(nameof(Index));
            }
        }

        // =========================
        // GETALL
        // =========================
        #region Llamadas a la API
        public async Task<IActionResult> GetAll()
        {
            return Json(new { data = await _serviceService.GetAllAsync() });
        }
        #endregion

        [HttpPost]
        public async Task<IActionResult> Activate(int id)
        {
            await _serviceService.ActivateAsync(id);

            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> Deactivate(int id)
        {
            await _serviceService.DeactivateAsync(id);

            return Json(new { success = true });
        }

    }   
}
