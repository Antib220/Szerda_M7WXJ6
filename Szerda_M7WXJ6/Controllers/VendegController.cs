using Szerda_M7WXJ6.Models;
using Microsoft.AspNetCore.Mvc;

namespace Szerda_M7WXJ6.Controllers
{
    [Route("api/vendegek")]
    [ApiController]
    public class VendegController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            EdzoteremContext context = new EdzoteremContext();
            return Ok(context.Vendeg.ToList());
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            EdzoteremContext context = new EdzoteremContext();
            var keresett = (from x in context.Vendeg
                            where x.VendegSk == id
                            select x).FirstOrDefault();
            if (keresett == null)
            {
                return NotFound($"Nincs #{id} azonosítóval vendég");
            }
            else
            {
                return Ok(keresett);
            }
        }

        [HttpPost("{id}/modositas")]
        public void Modositas(int id, [FromBody] Vendeg modositott)
        {
            EdzoteremContext context = new EdzoteremContext();
            var keresett = (from x in context.Vendeg
                            where x.VendegSk == id
                            select x).FirstOrDefault();
            keresett.BerletTipus = modositott.BerletTipus;
            keresett.Telefon = modositott.Telefon;
            context.SaveChanges();
        }
    }
}