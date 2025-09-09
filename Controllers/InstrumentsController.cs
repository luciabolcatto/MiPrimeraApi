using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MiPrimeraApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InstrumentController : ControllerBase
    {
        private static List<string> instruments = new() { "guitarra", "bateria", "piano" };

        //devuelve todos los instrumentos de la lista
        [HttpGet]
        public ActionResult GetInstruments()
        {
            return Ok(instruments);
        }

        // agrego nuevo valor /creo nuevo valor
        [HttpPost]
        public ActionResult AddNewInstrument([FromBody] string instrumentNew)
        {
            if (instrumentNew == null)
            {
                return BadRequest("el campo es obligatorio");
            }
            instruments.Add(instrumentNew);
            return Ok($"instrumento agregado a la lista:  {instrumentNew}");

        }

        // PUT actualizar nuevo instrumento
        [HttpPut("{instrumentIndex}")]
        public ActionResult UpdateInstrument([FromRoute] int instrumentIndex, [FromBody] string newInstrument)
        {
            if (newInstrument == null)
            {
                return BadRequest("el campo es obligatorio");
            }
            instruments[instrumentIndex] = newInstrument;
            return Ok($"instrumento agregado a la lista:  {newInstrument}, en posicion {instrumentIndex}");
        }

        // DELETE api/<InstrumentController>/5
        [HttpDelete("{instrumentIndex}")]
        public ActionResult DeleteInstrument([FromRoute] int instrumentIndex)
        {
            if (instrumentIndex < 0 || instrumentIndex >= instruments.Count)
            {
                return NotFound("Instrumento no encontrado");
            }
            instruments.RemoveAt(instrumentIndex);
            return Ok($"Instrumento de la posicion {instrumentIndex} eliminado correctamente");

        }
    }
}


