using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ldrs.Api.Features.Coupons.ListCoupons;
using Ldrs.Api.Features.Coupons.CreateCoupon;
using Ldrs.Api.Features.Coupons.UpdateCoupon;

namespace Ldrs.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CouponsController : ControllerBase
{
    private readonly IMediator _mediator;

    public CouponsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? category, [FromQuery] string? search)
    {
        var result = await _mediator.Send(new ListCouponsQuery(category, search));
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "influencer,admin")]
    public async Task<IActionResult> Create([FromBody] CreateCouponCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "influencer,admin")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCouponRequest request)
    {
        var command = new UpdateCouponCommand(
            id,
            request.Title,
            request.Description,
            request.Code,
            request.Discount,
            request.Brand,
            request.Expiry,
            request.Category,
            request.Image,
            request.OriginalPrice,
            request.Price,
            request.Location
        );

        var result = await _mediator.Send(command);

        if (result == null)
        {
            return NotFound();
        }

        return Ok(result);
    }

    [HttpGet("influencer/{influencerId}")]
    public async Task<IActionResult> ListByInfluencer(Guid influencerId)
    {
        var result = await _mediator.Send(new ListCouponsQuery(null, null, influencerId));
        return Ok(result);
    }
}
