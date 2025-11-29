using APIDePerfis.Data;
using APIDePerfis.Model;
using Microsoft.AspNetCore.Mvc;

namespace APIDePerfis.Controllers
{
    public class PerfilController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PerfilController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("registrar")]
        public async Task<ActionResult> Post([FromBody] Perfil p)
        {
            if(p == null)
            {
                return BadRequest("adicione valor");
            }
            await _context.perfil.AddAsync(p);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Post), new { id = p.Id }, p);
        }

        [HttpGet("buscar")]
        public async Task<ActionResult> Get(int id)
        {
            if (id == null || id == 0)
            {
                return BadRequest("adicione valor");
            }
            var o = await _context.perfil.FindAsync(id);
            var obj = new Perfil
            { 
               Id = o.Id,
               nome = o.nome,
               profissao = o.profissao,
               cargo = o.cargo,
               caminhoImagem = $"https://i.ibb.co/{o.caminhoImagem}"
            };

            return Ok(obj);
        }
    }
}
