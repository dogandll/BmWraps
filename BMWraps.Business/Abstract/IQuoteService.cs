using BMWraps.Business.DTOs;
using BMWraps.Entities.Enums;

namespace BMWraps.Business.Abstract;

public interface IQuoteService
{
    Task<QuoteCalculateResultDto> CalculateAsync(QuoteCalculateRequestDto request, CancellationToken cancellationToken = default);
    Task<QuoteCreateResultDto> CreateAsync(QuoteCreateRequestDto request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<QuoteListItemDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<QuoteDetailDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> UpdateStatusAsync(int id, QuoteStatus status, string? adminNotes, CancellationToken cancellationToken = default);
    Task<bool> UpdateItemPricesAsync(int quoteId, IReadOnlyDictionary<int, decimal> itemPrices, CancellationToken cancellationToken = default);
}
