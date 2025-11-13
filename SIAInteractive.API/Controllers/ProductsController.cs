using MediatR;
using Microsoft.AspNetCore.Mvc;
using SIAInteractive.Application.Common;
using SIAInteractive.Application.Common.Enums;
using SIAInteractive.Application.Products.Commands.CreateProduct;
using SIAInteractive.Application.Products.Commands.DeleteProduct;
using SIAInteractive.Application.Products.Commands.UpdateProduct;
using SIAInteractive.Application.Products.DTOs;
using SIAInteractive.Application.Products.Queries.GetProductById;
using SIAInteractive.Application.Products.Queries.GetProducts;

namespace SIAInteractive.API.Controllers
{
    [Route("api/[controller]")]
    public class ProductsController : BaseApiController
    {
        private readonly IMediator _mediator;

        public ProductsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Obtiene todos los productos con sus categorías.
        /// </summary>
        [HttpGet]
        public Task<IActionResult> Get() =>
            SafeExecute(() => _mediator.Send(new GetProductsQuery()));

        /// <summary>
        /// Obtiene un producto por su Id.
        /// </summary>
        [HttpGet("{id:int}")]
        public Task<IActionResult> Get(int id) =>
            SafeExecute(() => _mediator.Send(new GetProductByIdQuery(id)));

        /// <summary>
        /// Crea un nuevo producto.
        /// </summary>
        [HttpPost]
        public Task<IActionResult> Create([FromBody] CreateProductCommand request) =>
            SafeExecute(() => _mediator.Send(request));

        /// <summary>
        /// Actualiza un producto existente.
        /// </summary>
        [HttpPut("{id:int}")]
        public Task<IActionResult> Update(int id, [FromBody] UpdateProductCommand request)
        {
            if (id != request.ProductId)
            {
                var result = Result<ProductResponse>.Failure(
                    "El id de la ruta no coincide con el id del producto",
                    ResultErrorCode.BadRequest
                );
                return Task.FromResult<IActionResult>(BadRequest(result));
            }

            return SafeExecute(() => _mediator.Send(request));
        }

        /// <summary>
        /// Elimina un producto por su Id.
        /// </summary>
        [HttpDelete("{id:int}")]
        public Task<IActionResult> Delete(int id) =>
            SafeExecute(() => _mediator.Send(new DeleteProductCommand(id)));
    }
}
