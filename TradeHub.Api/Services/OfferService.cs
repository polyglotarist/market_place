using TradeHub.Api.Models;
using TradeHub.Api.Models.DTOs;
using TradeHub.Api.Repository.Interfaces;
using TradeHub.Api.Services.Interfaces;

namespace TradeHub.Api.Services;

public class OfferService(IOfferRepository repository, IOfferItemRepository offerItemRepository)
    : IOfferService
{
    private readonly IOfferRepository _repository =
        repository ?? throw new ArgumentNullException(nameof(repository));
    private readonly IOfferItemRepository _offerItemRepository =
        offerItemRepository ?? throw new ArgumentNullException(nameof(offerItemRepository));

    public async Task<IEnumerable<Offer>> GetAllOffersInTradeAsync(long tradeId)
    {
        return await _repository.GetAllOffersInTradeAsync(tradeId);
    }

    public async Task<Offer?> GetOfferAsync(long offerId)
    {
        return await _repository.GetOfferAsync(offerId);
    }

    public async Task<Offer> CreateOfferAsync(CreateOfferDTO offerDto)
    {
        return await _repository.CreateOfferAsync(offerDto);
    }

    public async Task<bool> UpdateOfferAsync(OfferDTO offerDto)
    {
        return await _repository.UpdateOfferAsync(offerDto);
    }

    public async Task<bool> DeleteOfferAsync(long offerId)
    {
        return await _repository.DeleteOfferAsync(offerId);
    }

    public async Task<IEnumerable<ReceivedOfferDTO>> GetReceivedOffersAsync(long userId)
    {
        return await _repository.GetReceivedOffersAsync(userId);
    }

    public async Task<OfferItemViewDto> AddItemToOfferAsync(long offerId, OfferItemCreateDto dto)
    {
        var offerItem = await _offerItemRepository.AddItemToOfferAsync((int)offerId, dto);
        return new OfferItemViewDto
        {
            Id = offerItem.Id,
            ItemId = offerItem.ItemId,
            ItemName = offerItem.Item?.Name ?? string.Empty,
            Quantity = offerItem.Quantity,
            Notes = offerItem.Notes,
        };
    }

    public async Task<IEnumerable<OfferItemViewDto>> GetOfferItemsAsync(long offerId)
    {
        var items = await _offerItemRepository.GetItemsByOfferAsync((int)offerId);
        return items.Select(oi => new OfferItemViewDto
        {
            Id = oi.Id,
            ItemId = oi.ItemId,
            ItemName = oi.Item?.Name ?? string.Empty,
            Quantity = oi.Quantity,
            Notes = oi.Notes,
        });
    }
}
