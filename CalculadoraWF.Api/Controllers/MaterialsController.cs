using CalculadoraWF.Business;
using CalculadoraWF.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CalculadoraWF.Api.Controllers
{
    [ApiController]
    [Route("api/materials")]
    public class MaterialsController : ControllerBase
    {
        private readonly MaterialService service;

        public MaterialsController(MaterialService service)
        {
            this.service = service;
        }

        [HttpGet]
        public ActionResult<List<Material>> GetAll() => service.GetAll();

        [HttpGet("{id:int}")]
        public ActionResult<Material> GetById(int id) =>
            service.GetById(id) is { } material ? material : NotFound();

        [HttpPost]
        public ActionResult<Material> Create(Material material)
        {
            var errors = service.Create(material, out var created);
            if (errors.Count > 0)
            {
                return BadRequest(errors);
            }

            return CreatedAtAction(nameof(GetById), new { id = created!.Id }, created);
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, Material material)
        {
            var errors = service.Update(id, material, out var found);
            if (errors.Count > 0)
            {
                return BadRequest(errors);
            }

            return found ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id) => service.Delete(id) ? NoContent() : NotFound();
    }
}
