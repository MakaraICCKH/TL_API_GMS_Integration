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
    [Route("api/customers")]
    [Authorize]
    public class BPsController : Controller
    {
        private readonly ISapServiceLayer _sap;
        public BPsController(ISapServiceLayer sap)
        {
            _sap = sap;
        }

        [HttpGet]
        public async Task<IActionResult> GetBPs()
        {
            string endpoint = "/view.svc/ICC_Api_Get_BPs_B1SLQuery";
            var result = await _sap.GetValueAsync(endpoint);
            return Ok(result);
        }

        [HttpGet("Group")]
        public async Task<IActionResult> GetBPGroup()
        {
            string endpoint = "/view.svc/ICC_Api_Get_BPGroup_B1SLQuery";
            var result = await _sap.GetValueAsync(endpoint);
            return Ok(result);
        }

        [HttpGet("Addresses")]
        public async Task<IActionResult> GetBPAddresses()
        {
            string endpoint = "/view.svc/ICC_Api_Get_BPAddresses_B1SLQuery";
            var result = await _sap.GetValueAsync(endpoint);
            return Ok(result);
        }

        
        [HttpGet("ContactPersons")]
        public async Task<IActionResult> GetBPContactPersons()
        {
            string endpoint = "/view.svc/ICC_Api_Get_BPContactPersons_B1SLQuery";
            var result = await _sap.GetValueAsync(endpoint);
            return Ok(result);
        }
    }
}
