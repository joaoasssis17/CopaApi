using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CopaApi.DTOs;
using CopaApi.Models;
using CopaHAS.Data;
using Microsoft.AspNetCore.Mvc;


namespace CopaApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class JogosController : ControllerBase
    {
        private readonly DataContext _context;

        public JogosController(DataContext context)
        {
            _context = context;
        }


        [HttpPost]
        public async Task<IActionResult> Add(Jogo jogo)
        {
            try
            {
                await _context.TB_JOGOS.AddAsync(jogo);
                await _context.SaveChangesAsync();
                return Ok(jogo);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message + " - " + ex.InnerException);
            }
        }

        [HttpGet("ObterTabela")]
        public async Task<IActionResult> Get()
        {
            try
            {
                var sql = @"--Query aqui";
                
                var resultado = await _context.Database.sqlQueryRaw<JogoDTO>(sql).ToListasync();
                
                return Ok(resultado);
            }
            catch
            {
                return BadRequest(ex.Message + " - " + ex.InnerException);
            }
        }
    }
}
