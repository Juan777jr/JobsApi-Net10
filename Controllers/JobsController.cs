using JobsApi.Models;
using JobsApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace JobsApi.Controllers;

[ApiController]
[Route("api/jobs")]
public class JobsController(JobRepository repository) : ControllerBase
{

    // GET /api/jobs ?_ page=18_per_page=3 (mismos nombres que usa json-server)
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery(Name = "_page")] int page = 1,
        [FromQuery(Name = "_per_page")] int perPage = 10)
    {

        // PENDIENTE: validar que page y perPage sean mayores que e
        var jobs = await repository.GetAllAsync(page, perPage);

        // EL frontend Lee "data". json-server tambien devuelve first, prev, next, Last,
        // pages e items (PENDIENTE: agregarLos con un SELECT COUNT(*) si se necesitan).
        return Ok(new { data = jobs });
    }

    // GET /api/jobs/5
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var job = await repository.GetByIdAsync(id);
        return job == null ? NotFound() : Ok(job);
    }

    // CHECKPOINT 3: crear, actualizar y eliminar se conectan a La base en el checkpoint 4.
    // Mientras tonto responden 501 (Not ImpLemented).
    [HttpPost]
    public IActionResult Create(Job job) => StatusCode(501);

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, Job job) => StatusCode(501);

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id) => StatusCode(501);
}