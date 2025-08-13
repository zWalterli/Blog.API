using Estapar.Contratante.Domain.DTOs;
using FluentValidation;

namespace Estapar.Contratante.Domain.Validators;

public class BoletoRequestValidator : AbstractValidator<BoletoRequest>
{
    public BoletoRequestValidator()
    {
        RuleFor(x => x.Chave)
            .NotEmpty().WithMessage("Chave é obrigatória.")
            .MaximumLength(100).WithMessage("Chave não pode exceder 100 caracteres.");
    }
}