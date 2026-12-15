
using CoreWebAPI.DTOs;
using System.Text.Json;

namespace CoreWebAPI.Services
{
    public class B1_ItemService
    {
        private readonly ISapServiceLayer _sap;

        public B1_ItemService(ISapServiceLayer sap)
        {
            _sap = sap;
        }

        public async Task<List<ItemDto>> GetItemsAsync()
        {
            var result = await _sap.GetAsync("/Items?$select=ItemCode,ItemName,InventoryUOM,Valid");

            using var doc = JsonDocument.Parse(result);
            var items = JsonSerializer.Deserialize<List<ItemDto>>(doc.RootElement.GetProperty("value").GetRawText());

            return items ?? new List<ItemDto>();
        }
    }
}
