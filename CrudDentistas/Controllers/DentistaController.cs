using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CrudDentistas.Data;
using CrudDentistas.Models;

namespace CrudDentistas.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DentistasController : ControllerBase
{
    private readonly AppDbContext _context;

    public DentistasController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/dentistas
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Dentista>>> GetAll()
    {
        return await _context.Dentistas.ToListAsync();
    }

    // GET: api/dentistas/1
    [HttpGet("{id}")]
    public async Task<ActionResult<Dentista>> GetById(int id)
    {
        var dentista = await _context.Dentistas.FindAsync(id);

        if (dentista == null)
            return NotFound();

        return dentista;
    }

    // POST: api/dentistas
    [HttpPost]
    public async Task<ActionResult<Dentista>> Create(Dentista dentista)
    {
        try
        {
            _context.Dentistas.Add(dentista);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = dentista.Id }, dentista);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensagem = "Erro ao criar dentista.", detalhe = ex.Message });
        }
    }

    // PUT: api/dentistas/1
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Dentista dentista)
    {
        if (id != dentista.Id)
            return BadRequest(new { mensagem = "O id da URL não corresponde ao id do dentista." });

        try
        {
            _context.Entry(dentista).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensagem = "Erro ao atualizar dentista.", detalhe = ex.Message });
        }
    }

    // DELETE: api/dentistas/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var dentista = await _context.Dentistas.FindAsync(id);

            if (dentista == null)
                return NotFound(new { mensagem = $"Dentista com id {id} não encontrado." });

            _context.Dentistas.Remove(dentista);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { mensagem = "Erro ao deletar dentista.", detalhe = ex.Message });
        }
    }
}