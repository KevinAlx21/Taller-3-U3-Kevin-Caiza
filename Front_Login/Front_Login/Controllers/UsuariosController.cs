using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Front_Login.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Front_Login.Controllers
{
    
    public class UsuariosController : Controller
    {
        private readonly HttpClient _httpClient;

        public UsuariosController()
        {
            _httpClient = new HttpClient();
        }

        public async Task<IActionResult> Index()
        {
            var usuarios = await GetUsuariosAsync();
            return View(usuarios);
        }

        public async Task<List<Usuario>> GetUsuariosAsync()
        {
            string url_api = "http://localhost:8080/api/usuario";
            List<Usuario> usuarios = new List<Usuario>();
   
            try
            {
                HttpResponseMessage reponse =
                    await _httpClient.GetAsync(url_api);

                if (reponse.IsSuccessStatusCode)
                {
                    string json = await reponse.Content.ReadAsStringAsync();
                    usuarios = JsonConvert.DeserializeObject<List<Usuario>>(json);

                }
            }
            catch (Exception ex)
            {

            }

            return usuarios;
        }
      


    }
}

