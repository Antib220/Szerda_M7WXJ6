using Szerda_M7WXJ6.Models;
using Microsoft.AspNetCore.Mvc;

namespace Szerda_M7WXJ6.Controllers
{
    [Route("api/foglalasok")]
    [ApiController]
    public class FoglalasController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            EdzoteremContext context = new EdzoteremContext();
            var foglalasok = from x in context.Foglalas
                             select new
                             {
                                 x.FoglalasSk,
                                 VendegNev = x.VendegFkNavigation.Nev,
                                 EdzesNev = x.EdzesFkNavigation.Megnevezes,
                                 x.Letszam
                             };
            return Ok(foglalasok.ToList());
        }

        [HttpPost]
        public void Post([FromBody] Foglalas ujFoglalas)
        {
            EdzoteremContext context = new EdzoteremContext();
            ujFoglalas.FoglalasDatuma = DateTime.Now;
            context.Foglalas.Add(ujFoglalas);
            context.SaveChanges();
        }

        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            EdzoteremContext context = new EdzoteremContext();
            var torlendo = (from x in context.Foglalas
                            where x.FoglalasSk == id
                            select x).FirstOrDefault();
            context.Remove(torlendo);
            context.SaveChanges();
        }
    }
}