using JobsApi.Models;
using JobsApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace JobsApi.Controllers;

[ApiController]
[Route("api/jobs")]
public class JobsController(JobRepository repository) : ControllerBase
{
    // GET /api/jobs ?_ page=1&_per_page=3
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery(Name = "_page")] int page = 1,
        [FromQuery(Name = "_per_page")] int perPage = 10)
    {

        // PENDIENTE: validar que page y perPage sean mayores que 0
        var jobs = await repository.GetAllAsync(page, perPage);

        // EL frontend Lee "data". json-server tambien devuelve first, prev, next, Last,
        // pages e items (PENDIENTE: agregarLos con un SELECT COUNT(*) si se necesitan).
        return Ok(new { data = jobs });
    }

    // GET /api/jobs/5
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var job = await repository. GetByIdAsync(id);
        return job is null ? NotFound() : Ok(job);
    }

    // POST /api/jobs
    [HttpPost]
    public async Task<IActionResult> Create(Job job)
    {
        var created = await repository.CreateAsync(job);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT /api/jobs/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Job job)
    {
        var updated = await repository.UpdateAsync(id, job);
        return updated ? Ok(job) : NotFound();
    }

    // DELETE /api/jobs/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await repository.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}