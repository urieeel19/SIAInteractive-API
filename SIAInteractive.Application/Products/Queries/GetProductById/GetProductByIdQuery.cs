using MediatR;
using SIAInteractive.Application.Common;
using SIAInteractive.Application.Products.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIAInteractive.Application.Products.Queries.GetProductById
{
    public record GetProductByIdQuery(int ProductId) : IRequest<Result<ProductResponse>>;
}
