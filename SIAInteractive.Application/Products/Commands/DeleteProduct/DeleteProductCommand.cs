using MediatR;
using SIAInteractive.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIAInteractive.Application.Products.Commands.DeleteProduct
{
    public record DeleteProductCommand(int ProductId) : IRequest<Result<Unit>>;
}
