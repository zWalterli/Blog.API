using Estapar.Contratante.Domain.DTOs;

namespace Estapar.Contratante.Domain.Interfaces.Services;

public interface IBoletoService
{
    Task<BoletoResponse> ObterAsync(BoletoRequest request, CancellationToken cancellationToken);
}