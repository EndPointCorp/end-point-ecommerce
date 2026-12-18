// Copyright 2025 End Point Corporation. Apache License, version 2.0.

using Microsoft.AspNetCore.Mvc;
using EndPointEcommerce.WebApi.ResourceModels;
using EndPointEcommerce.WebApi.Services;
using EndPointEcommerce.Domain.Services;
using EndPointEcommerce.Domain.Exceptions;
using EndPointEcommerce.Domain.Interfaces;
using EndPointEcommerce.Domain.Entities;

namespace EndPointEcommerce.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UcpController : ControllerBase
    {
        private readonly IUcpCartCreator _ucpCartCreator;

        public UcpController(IUcpCartCreator ucpCartCreator)
        {
            _ucpCartCreator = ucpCartCreator;
        }

        // POST: api/Ucp/Carts
        [HttpPost("Carts")]
        public async Task<ActionResult<UcpCartResponse>> PostCarts(
            [FromHeader(Name = "X-API-Key")] string? apiKey,
            [FromBody] UcpCartRequest payload
        ) {
            if (Request.Headers["X-API-Key"].Count != 1) return Unauthorized();

            try
            {
                var response = await _ucpCartCreator.CreateCart(payload, apiKey);
                return Ok(response);
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized();
            }
            catch (EntityNotFoundException ex)
            {
                return NotFound(new ErrorMessage(ex));
            }
            catch (Exception)
            {
                return StatusCode(500);
            }
        }
    }
}
