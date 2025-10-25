using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
namespace ColorAleatorioApi.Controllers
{
    [ApiController]
    [Route("api/aleatorios/")]
    public class ColorAleatorioController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ColorAleatorioController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet("color")]
        public IActionResult ColorHexadecimalAleatorio()
        {
            Random random = new Random();
            string[] caracterHexadecimal = { "0", "1", "2", "3","4","5", "6", "7", "8", "9", "A", "B", "C", "D", "E","F" };
            string codigoColor = "#";
            for (int i = 0; i < 6; i++)
            {
                int indice = random.Next(0, 16);
                codigoColor += caracterHexadecimal[indice];
            }
            
            return Ok(codigoColor);
        }
    }
}
