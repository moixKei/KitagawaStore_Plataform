using System.Diagnostics;
using DSW_project.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace DSW_project.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var productos = new List<Producto>();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7086/api/");
                client.Timeout = TimeSpan.FromMinutes(5);
                var response = await client.GetAsync("productos");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    productos = JsonConvert.DeserializeObject<List<Producto>>(json);
                }
            }

            return View(productos);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Nosotros()
        {
            return View();
        }

        public IActionResult Compra()
        {
            return View();
        }
        
        public IActionResult FAQ()
        {
            return View();
        }
        public IActionResult Contacto()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        public async Task<IActionResult> TodosProductos()
        {
            List<Producto> productos = new();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7086/api/Kitagawa/");
                HttpResponseMessage response = await client.GetAsync($"productos");

                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    productos = JsonConvert.DeserializeObject<List<Producto>>(apiResponse);
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Error al obtener productos desde la API.");
                }
            }

            return View(productos);
        }
        public async Task<IActionResult> MangasProductos()
        {
            List<Producto> productos = new();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7086/api/Kitagawa/");

                int idCategoria = 1; // ID de la categoría Manga
                HttpResponseMessage response = await client.GetAsync($"productos/categoria/{idCategoria}");

                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    productos = JsonConvert.DeserializeObject<List<Producto>>(apiResponse);
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Error al obtener productos desde la API.");
                }
            }

            return View(productos);
        }
        public async Task<IActionResult> ComicsProductos()
        {
            List<Producto> productos = new();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7086/api/Kitagawa/");

                int idCategoria = 2; // ID de la categoría Comic
                HttpResponseMessage response = await client.GetAsync($"productos/categoria/{idCategoria}");

                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    productos = JsonConvert.DeserializeObject<List<Producto>>(apiResponse);
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Error al obtener productos desde la API.");
                }
            }

            return View(productos);
        }
        public async Task<IActionResult> LibrosProductos()
        {
            List<Producto> productos = new();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7086/api/Kitagawa/");

                int idCategoria = 3; // ID de la categoría Libro
                HttpResponseMessage response = await client.GetAsync($"productos/categoria/{idCategoria}");

                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    productos = JsonConvert.DeserializeObject<List<Producto>>(apiResponse);
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Error al obtener productos desde la API.");
                }
            }

            return View(productos);
        }
        public async Task<IActionResult> FigurasProductos()
        {
            List<Producto> productos = new();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7086/api/Kitagawa/");

                int idCategoria = 4; // ID de la categoría de Figruas
                HttpResponseMessage response = await client.GetAsync($"productos/categoria/{idCategoria}");

                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    productos = JsonConvert.DeserializeObject<List<Producto>>(apiResponse);
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Error al obtener productos desde la API.");
                }
            }

            return View(productos);
        }
    }
}
