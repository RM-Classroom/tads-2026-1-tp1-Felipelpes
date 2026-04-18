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
        public class ClienteController : ControllerBase
        {
            private readonly LocadoraContext _context;

            public ClienteController(LocadoraContext context)
            {
                _context = context;
            }

           
            [HttpGet]
            public async Task<ActionResult<IEnumerable<Cliente>>> GetClientes()
            {
                return await _context.Clientes.ToListAsync();
            }

            [HttpGet("{id}")]
            public async Task<ActionResult<Cliente>> GetCliente(int id)
            {
                var cliente = await _context.Clientes.FindAsync(id);

                if (cliente == null)
                {
                    return NotFound();
                }

                return cliente;
            }

          
            [HttpPut("{id}")]
            public async Task<IActionResult> PutCliente(int id, Cliente cliente)
            {
                if (id != cliente.Id)
                {
                    return BadRequest("O ID da URL não corresponde ao ID do cliente.");
                }

                _context.Entry(cliente).State = EntityState.Modified;

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ClienteExists(id))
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
            public async Task<ActionResult<Cliente>> PostCliente(Cliente cliente)
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                _context.Clientes.Add(cliente);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetCliente), new { id = cliente.Id }, cliente);
            }

            [HttpDelete("{id}")]
            public async Task<IActionResult> DeleteCliente(int id)
            {
                var cliente = await _context.Clientes.FindAsync(id);

                if (cliente == null)
                {
                    return NotFound();
                }

                _context.Clientes.Remove(cliente);
                await _context.SaveChangesAsync();

                return NoContent();
            }

            private bool ClienteExists(int id)
            {
                return _context.Clientes.Any(e => e.Id == id);
            }
        }
    }

