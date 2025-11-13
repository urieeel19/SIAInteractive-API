using MediatR;
using SIAInteractive.Application.Common;
using SIAInteractive.Application.Products.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIAInteractive.Application.Products.Commands.CreateProduct
{
    public record CreateProductCommand(string Name,string Description,string Image,int[] CategoryIds) : IRequest<Result<ProductResponse>>;
}
