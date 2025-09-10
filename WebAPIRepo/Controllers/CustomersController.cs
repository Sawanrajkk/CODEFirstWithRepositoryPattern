using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPIRepo.Models;
using WebAPIRepo.Repos;

namespace WebAPIRepo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerRepo _repo;

        public CustomersController(ICustomerRepo repo)
        {
            _repo = repo;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Customer>>> GetAll()
        {
            var result = await _repo.GetAll();
            return Ok(result);
        }
        [HttpGet("{id}")]

        public async Task<ActionResult<Customer>> Get(int id)
        {
            var result = await _repo.GetById(id);
            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }
        [HttpPost]
        public async Task<ActionResult<Customer>> Post( Customer customer)
        {
            await _repo.Add(customer);
            return CreatedAtAction(nameof(Get), new { id = customer.Id }, customer);
        }
        [HttpPut]
        public async Task<ActionResult>Put(int id,Customer customer)
        {
            if (id != customer.Id)
            {
                return BadRequest();
            }
            await _repo.Update(customer);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _repo.DeleteById(id);
            return Ok("Deleted");
        }

    }
}
