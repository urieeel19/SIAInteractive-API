using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIAInteractive.Application.Products.Commands.CreateProduct
{
    public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
    {
        public CreateProductCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("El nombre es obligatorio")
                .MaximumLength(100).WithMessage("El nombre no puede superar los 100 caracteres");

            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("La descripción no puede superar los 500 caracteres");

            RuleFor(x => x.Image)
                .MaximumLength(200).WithMessage("El nombre de la imagen no puede superar los 200 caracteres");

            RuleFor(x => x.CategoryIds)
                .NotEmpty()
                .WithMessage("Debe indicar al menos una categoría válida");
            
            RuleForEach(x => x.CategoryIds)
                .GreaterThan(0)
                .WithMessage("El Id de categoría debe ser mayor a 0");

        }
    }
}
