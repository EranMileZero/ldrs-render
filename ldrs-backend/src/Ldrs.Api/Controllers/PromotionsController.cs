using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Ldrs.Api.Features.Promotions.ListPromotions;
using Ldrs.Api.Features.Promotions.CreatePromotion;
using Ldrs.Api.Features.Promotions.AddCouponToPromotion;

namespace Ldrs.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class PromotionsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PromotionsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> List()
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userIdString == null || !Guid.TryParse(userIdString, out var userId)) return Unauthorized();

        var result = await _mediator.Send(new ListPromotionsQuery(userId));
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePromotionRequest request)
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userIdString == null || !Guid.TryParse(userIdString, out var userId)) return Unauthorized();

        var command = new CreatePromotionCommand(
            request.Name,
            request.Budget,
            request.Status,
            request.Reach,
            request.Coupons,
            userId
        );

        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpPost("{id}/coupons")]
    public async Task<IActionResult> AddCoupon(Guid id, [FromBody] AddCouponToPromotionRequest request)
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userIdString == null || !Guid.TryParse(userIdString, out var userId)) return Unauthorized();

        var command = new AddCouponToPromotionCommand(id, request.CouponId, userId);
        var result = await _mediator.Send(command);

        if (result == null) return NotFound();

        return Ok(result);
    }
}
