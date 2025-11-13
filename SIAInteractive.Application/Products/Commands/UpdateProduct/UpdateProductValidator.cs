using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIAInteractive.Application.Products.Commands.UpdateProduct
{
    public class UpdateProductValidator : AbstractValidator<UpdateProductCommand>
    {
        public UpdateProductValidator()
        {
            RuleFor(x => x.ProductId)
                .GreaterThan(0).WithMessage("Debe indicar un Id de producto válido");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("El nombre es obligatorio")
                .MaximumLength(100).WithMessage("El nombre no puede superar los 100 caracteres");

            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("La descripción no puede superar los 500 caracteres");

            RuleFor(x => x.Image)
                .MaximumLength(200).WithMessage("El nombre de la imagen no puede superar los 200 caracteres");

            RuleFor(x => x.CategoryIds)
                .NotEmpty().WithMessage("Debe indicar al menos una categoría válida")
                .Must(ids => ids.All(id => id > 0))
                .WithMessage("Todos los IDs de categoría deben ser mayores a 0");
        }
    }
}
