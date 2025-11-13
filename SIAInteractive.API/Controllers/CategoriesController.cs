using MediatR;
using Microsoft.AspNetCore.Mvc;
using SIAInteractive.Application.Categories.Queries.GetCategories;

namespace SIAInteractive.API.Controllers
{
    [Route("api/[controller]")]
    public class CategoriesController : BaseApiController
    {
        private readonly IMediator _mediator;

        public CategoriesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Obtiene todas las categorías.
        /// </summary>
        [HttpGet]
        public Task<IActionResult> Get() =>
            SafeExecute(() => _mediator.Send(new GetCategoriesQuery()));
    }
}
