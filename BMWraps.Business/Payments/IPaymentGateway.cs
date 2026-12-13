namespace BMWraps.Business.Payments;

/// <summary>
/// Gelecek ödeme sağlayıcıları (iyzico / PayTR) için genişletilebilir sözleşme.
/// Kart bilgisi asla kendi veritabanımızda saklanmaz.
/// </summary>
public interface IPaymentGateway
{
    string ProviderName { get; }
    Task<PaymentInitResult> InitializeAsync(PaymentInitRequest request, CancellationToken cancellationToken = default);
    Task<PaymentConfirmResult> ConfirmAsync(PaymentConfirmRequest request, CancellationToken cancellationToken = default);
}

public sealed record PaymentInitRequest(
    string OrderNumber,
    decimal Amount,
    string Currency,
    string CustomerEmail,
    string CustomerName,
    string CallbackUrl,
    string? Description);

public sealed record PaymentInitResult(
    bool Success,
    string? RedirectUrl,
    string? ProviderReference,
    string? ErrorMessage);

public sealed record PaymentConfirmRequest(
    string ProviderReference,
    IReadOnlyDictionary<string, string> ProviderPayload);

public sealed record PaymentConfirmResult(
    bool Success,
    string? TransactionId,
    string? ErrorMessage);
