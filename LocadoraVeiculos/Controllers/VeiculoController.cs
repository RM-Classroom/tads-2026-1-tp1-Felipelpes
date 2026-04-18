using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LocadoraVeiculos.Data;
using LocadoraVeiculos.Models;

namespace LocadoraVeiculos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VeiculoController : ControllerBase
    {
        private readonly LocadoraContext _context;

        public VeiculoController(LocadoraContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Veiculo>>> GetVeiculos()
        {
            
            return await _context.Veiculos
                .Include(v => v.Fabricante)
                .Include(v => v.Categoria)
                .ToListAsync();
        }

        
        [HttpGet("{id}")]
        public async Task<ActionResult<Veiculo>> GetVeiculo(int id)
        {
            var veiculo = await _context.Veiculos
                .Include(v => v.Fabricante)
                .Include(v => v.Categoria)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (veiculo == null)
            {
                return NotFound();
            }

            return veiculo;
        }
        [HttpGet("por_fabricante/{fabricanteId}")]
        public async Task<ActionResult<IEnumerable<Veiculo>>> GetVeiculosPorFabricante(int fabricanteId)
        {
            var veiculos = await _context.Veiculos
                .Include(v => v.Fabricante)
                .Include(v => v.Categoria)
                .Where(v => v.FabricanteId == fabricanteId)
                .ToListAsync();

            return veiculos;
        }
        [HttpGet("por_categoria/{categoriaId}")]
        public async Task<ActionResult<IEnumerable<Veiculo>>> GetVeiculosPorCategoria(int categoriaId)
        {
            var veiculos = await _context.Veiculos
                .Include(v => v.Fabricante)      
                .Include(v => v.Categoria)     
                .Where(v => v.CategoriaId == categoriaId)
                .ToListAsync();

            return veiculos;
        }
       

        [HttpPut("{id}")]
        public async Task<IActionResult> PutVeiculo(int id, Veiculo veiculo)
        {
            if (id != veiculo.Id)
            {
                return BadRequest("O ID da URL não corresponde ao ID do veículo.");
            }

            
            _context.Entry(veiculo).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!VeiculoExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

       
        [HttpPost]
        public async Task<ActionResult<Veiculo>> PostVeiculo(Veiculo veiculo)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            
            if (veiculo.Fabricante != null || veiculo.Categoria != null)
            {
                veiculo.Fabricante = null;
                veiculo.Categoria = null;
            }

            _context.Veiculos.Add(veiculo);
            await _context.SaveChangesAsync();

           
            var veiculoCriado = await _context.Veiculos
                .Include(v => v.Fabricante)
                .Include(v => v.Categoria)
                .FirstOrDefaultAsync(v => v.Id == veiculo.Id);

            return CreatedAtAction(nameof(GetVeiculo), new { id = veiculo.Id }, veiculoCriado);
        }

        
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteVeiculo(int id)
        {
            var veiculo = await _context.Veiculos.FindAsync(id);

            if (veiculo == null)
            {
                return NotFound();
            }

            _context.Veiculos.Remove(veiculo);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool VeiculoExists(int id)
        {
            return _context.Veiculos.Any(e => e.Id == id);
        }
    }
}
