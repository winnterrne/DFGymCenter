using OOAD.Application.DTOs;

namespace OOAD.Application.Common.Interfaces;

public interface IPaymentGatewayService
{
    Task<ProcessPaymentRespone> ProcessPaymentAsync(
        ProcessPaymentRequest request,
        CancellationToken ct = default
    );
    Task<bool> HandleVnpayCallbackAsync(IDictionary<string, string> queryParams, CancellationToken ct = default);
    Task<bool> HandleZalopayCallbackAsync(string? appTransId, CancellationToken ct = default);
}
