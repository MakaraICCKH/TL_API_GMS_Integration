using CoreWebAPI.DTOs;
using CoreWebAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Http;
using System.Text.Json;

namespace CoreWebAPI.Controllers
{
    [ApiController]
    [Route("api/items")]
    [Authorize]
    public class ItemsController : Controller
    {
        private readonly ISapServiceLayer _sap;
        public ItemsController(ISapServiceLayer sap)
        {
            _sap = sap;
        }

        [HttpGet]
        public async Task<IActionResult> GetItems()
        {
            string endpoint = "/view.svc/ICC_Api_Get_Items_B1SLQuery";
            var result = await _sap.GetValueAsync(endpoint);
            return Ok(result);   
        }

        [HttpGet("ItemGroup")]
        public async Task<IActionResult> GetItemGroups()
        {
            string endpoint = "/view.svc/ICC_Api_Get_ItemGroup_B1SLQuery";
            var result = await _sap.GetValueAsync(endpoint);
            return Ok(result);
        }

        [HttpGet("ItemBrand")]
        public async Task<IActionResult> GetItemBrands()
        {
            string endpoint = "/view.svc/ICC_Api_Get_ItemBrand_B1SLQuery";
            var result = await _sap.GetValueAsync(endpoint);
            return Ok(result);
        }

        [HttpGet("ItemStock")]
        public async Task<IActionResult> GetItemStock()
        {
            string endpoint = "/view.svc/ICC_Api_Get_ItemStock_B1SLQuery";
            var result = await _sap.GetValueAsync(endpoint);
            return Ok(result);
        }

        [HttpGet("Warehouse")]
        public async Task<IActionResult> GetWarehouses()
        {
            string endpoint = "/view.svc/ICC_Api_Get_Warehouse_B1SLQuery";
            var result = await _sap.GetValueAsync(endpoint);
            return Ok(result);
        }

        [HttpGet("TaxGroup")]
        public async Task<IActionResult> GetTaxGroups()
        {
            string endpoint = "/view.svc/ICC_Api_Get_TaxGroup_B1SLQuery";
            var result = await _sap.GetValueAsync(endpoint);
            return Ok(result);
        }
    }
}
