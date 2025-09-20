using FarmaciaCRUD.Data;
using FarmaciaCRUD.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FarmaciaCRUD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FarmaciaController : ControllerBase
    {
        private readonly AppDbContext _context;
        public FarmaciaController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public ActionResult<List<ProdutosFarmaciaModel>> GetAll()
        {
            var produtos = _context.ProdutosFarmacia.ToList();
            return Ok(produtos);
        }
        [HttpGet("{id}")]
        public ActionResult<ProdutosFarmaciaModel> GetByID(int id)
        {
            var produto = _context.ProdutosFarmacia.Find(id);
            if (produto == null)
            {
                return NotFound("Registro não existe");
            }
            return Ok(produto);
        }
        [HttpPost]
        public ActionResult<ProdutosFarmaciaModel> CreateProduct(ProdutosFarmaciaModel produtoModel)
        {
            if (produtoModel == null)
            {
                return BadRequest("Ocorreu um erro na solicitação");
            }
            _context.ProdutosFarmacia.Add(produtoModel);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetByID), new { id = produtoModel.id }, produtoModel);
        }
        [HttpPut("{id}")]
        public ActionResult<ProdutosFarmaciaModel> UpdateProduct(ProdutosFarmaciaModel produtoModel, int id)
        {
            if (id != produtoModel.id)
            {
                return BadRequest("ID inválido");
            }
            var produto = _context.ProdutosFarmacia.Find(id);
            if (produto == null)
            {
                return NotFound("Registro não existe");
            }
            produto.Codigo = produtoModel.Codigo;
            produto.Descricao = produtoModel.Descricao;
            produto.QuantidadeEmEstoque = produtoModel.QuantidadeEmEstoque;
            produto.CodigoTipoUnidade = produtoModel.CodigoTipoUnidade;
            produto.Observacao = produtoModel.Observacao;
            _context.ProdutosFarmacia.Update(produto);
            _context.SaveChanges();
            return Ok(produto);
        }
        [HttpDelete("{id}")]
        public ActionResult DeleteProduct(int id)
        {
            var produto = _context.ProdutosFarmacia.Find(id);
            if (produto == null)
            {
                return NotFound("Registro não existe");
            }
            _context.ProdutosFarmacia.Remove(produto);
            _context.SaveChanges();
            return Ok("Registro deletado com sucesso");
        }
    }
}
