using FLM_PLAPP.DTOS;
using FLM_PLAPP.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;

namespace FLM_PLAPP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValidationController : ControllerBase
    {
        private readonly PlappContext _context;
        private readonly IHttpClientFactory _httpClientFactory;

        public ValidationController(PlappContext context,IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
        }

        [HttpPost]
        [Route("ValidatePan")]
        public ActionResult ValidatePan(PanCardDTO panCard) {

        var pan = _context.Pancardmasters.FirstOrDefault(pan=>pan.Pancard == panCard.Pancard);
            if (pan != null)
            {
                return Ok("Pan card number is valid.");
            }
            else
            {
                return BadRequest("Pan card number is invalid.");
            }

        }

        [HttpGet]

        [Route("CallingExternalApi")]

        public async Task<ActionResult> GetExternalapi() 
        {

            var httpclient = _httpClientFactory.CreateClient();
   

            var response = await httpclient.GetStringAsync("https://api.restful-api.dev/objects");

            return Ok(response);



        }

        [HttpPost]

        [Route("PostProduct")]

        public async Task<ActionResult> PostProducts(productdto product)
        {

            var httpclient = _httpClientFactory.CreateClient();

            using StringContent content = new StringContent(System.Text.Json.JsonSerializer.Serialize(product), System.Text.Encoding.UTF8, "application/json");
            var response = await httpclient.PostAsync("https://api.restful-api.dev/objects", content);

            if (response.IsSuccessStatusCode)
            {
                return Ok("Product posted successfully.");
            }
            else
            {
                return BadRequest("Failed to post product.");
            }

        }

    }
}
