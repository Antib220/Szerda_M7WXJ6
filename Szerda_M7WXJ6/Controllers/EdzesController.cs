using Microsoft.AspNetCore.Mvc;
using Szerda_M7WXJ6.Models;

namespace Szerda_M7WXJ6.Controllers
{
    [Route("api/edzesek")]
    [ApiController]
    public class EdzesController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            EdzoteremContext context = new EdzoteremContext();
            var edzesek = from x in context.Edzes
                          orderby x.Idopont
                          select new
                          {
                              x.EdzesSk,
                              x.Megnevezes,
                              EdzoNev = x.EdzoFkNavigation.Nev,
                              x.Idopont,
                              x.Kapacitas,
                              x.Ar,
                              x.KepUrl,
                              Foglalt = (from f in x.Foglalas select f.Letszam).Sum()
                          };
            return Ok(edzesek.ToList());
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            EdzoteremContext context = new EdzoteremContext();
            var keresett = (from x in context.Edzes
                            where x.EdzesSk == id
                            select new
                            {
                                x.EdzesSk,
                                x.Megnevezes,
                                EdzoNev = x.EdzoFkNavigation.Nev,
                                Resztvevok = (from f in x.Foglalas
                                              select f.VendegFkNavigation.Nev).ToList()
                            }).FirstOrDefault();
            if (keresett == null)
            {
                return NotFound($"Nincs #{id} azonosítóval edzés");
            }
            else
            {
                return Ok(keresett);
            }
        }

        [HttpPost("{id}/ar")]
        public void ArModositas(int id, [FromBody] int ujAr)
        {
            EdzoteremContext context = new EdzoteremContext();
            var keresett = (from x in context.Edzes
                            where x.EdzesSk == id
                            select x).FirstOrDefault();
            keresett.Ar = ujAr;
            context.SaveChanges();
        }
    }
}