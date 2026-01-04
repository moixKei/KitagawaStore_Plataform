using DSW_project.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace DSW_project.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly string _apiBaseUrl = "https://localhost:7086/api/Usuarios/";
        private static readonly HttpClient _httpClient = new HttpClient(); // ✅ HttpClient estático

        static UsuarioController()
        {
            _httpClient.BaseAddress = new Uri("https://localhost:7086/api/");
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(
                new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
        }

        // LISTAR USUARIOS
        public async Task<IActionResult> ListaUsuarios()
        {
            try
            {
                var response = await _httpClient.GetAsync("Usuarios");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var usuarios = JsonConvert.DeserializeObject<List<Usuario>>(json);
                    return View(usuarios);
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error: {ex.Message}";
            }
            return View(new List<Usuario>());
        }

        // REGISTRO DE USUARIO
        public IActionResult Registro() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registro(RegistroRequest reg)
        {
            if (!ModelState.IsValid)
            {
                return View(reg);
            }

            try
            {
                var json = JsonConvert.SerializeObject(reg);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("Usuarios/register", content);

                if (response.IsSuccessStatusCode)
                {
                    var mensaje = await response.Content.ReadAsStringAsync();
                    TempData["SuccessMessage"] = mensaje;
                    return RedirectToAction("Login");
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    ViewBag.Mensaje = error;
                }
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = $"Error: {ex.Message}";
            }

            return View(reg);
        }

        // LOGIN MEJORADO
        public IActionResult Login() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            if (!ModelState.IsValid)
            {
                return View(request);
            }

            try
            {
                var json = JsonConvert.SerializeObject(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("Usuarios/login", content);

                if (response.IsSuccessStatusCode)
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    var usuario = JsonConvert.DeserializeObject<Usuario>(jsonResponse);

                    // ✅ Guardar MÁS datos en sesión
                    HttpContext.Session.SetString("UserId", usuario.IdUsuario.ToString());
                    HttpContext.Session.SetString("UserName", usuario.Nombre);
                    HttpContext.Session.SetString("UserRole", usuario.Rol);
                    HttpContext.Session.SetString("UserEmail", usuario.Correo);

                    TempData["SuccessMessage"] = $"¡Bienvenido {usuario.Nombre}!";

                    // Redirigir según rol
                    return usuario.Rol.ToLower() == "administrador"
                        ? RedirectToAction("Index", "Kitagawa")
                        : RedirectToAction("Index", "Home");
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    ViewBag.Error = errorContent;
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error: {ex.Message}";
            }

            return View(request);
        }

        // CAMBIAR CONTRASEÑA MEJORADO
        public IActionResult CambiarContraseña() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarContraseña(int idUsuario, string actual, string nueva)
        {
            try
            {
                var body = new { ContraseñaActual = actual, NuevaContraseña = nueva };
                var json = JsonConvert.SerializeObject(body);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"Usuarios/cambiar-password/{idUsuario}", content);

                if (response.IsSuccessStatusCode)
                {
                    var mensaje = await response.Content.ReadAsStringAsync();
                    TempData["SuccessMessage"] = mensaje;
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    TempData["ErrorMessage"] = error;
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error: {ex.Message}";
            }

            return View();
        }

        // DETALLE DE USUARIO
        public async Task<IActionResult> Detalle(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"Usuarios/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var usuario = JsonConvert.DeserializeObject<Usuario>(json);
                    return View(usuario);
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error: {ex.Message}";
            }

            return NotFound();
        }

        // LOGOUT
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["SuccessMessage"] = "Sesión cerrada correctamente";
            return RedirectToAction("Index", "Home");
        }
    }
}