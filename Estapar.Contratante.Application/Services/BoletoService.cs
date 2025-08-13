using Estapar.Contratante.Domain.DTOs;
using Estapar.Contratante.Domain.Interfaces.Services;

namespace Estapar.Contratante.Application.Services;

public class BoletoService : IBoletoService
{
    public async Task<BoletoResponse> ObterAsync(BoletoRequest request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
