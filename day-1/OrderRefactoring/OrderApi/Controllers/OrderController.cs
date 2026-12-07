using Microsoft.AspNetCore.Mvc;
using OrderApi.Contracts;
using OrderApi.Services;

namespace OrderApi.Controllers;

[ApiController]
[Route("api/orders")]
public sealed class OrderController(IOrderService orderService) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<OrderResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<OrderResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<OrderResponse>> Create(
        [FromBody] CreateOrderRequest? request,
        CancellationToken cancellationToken)
    {
        if (request is null)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid order",
                Detail = "A request body is required.",
                Status = StatusCodes.Status400BadRequest
            });
        }

        try
        {
            var result = await orderService.PlaceOrderAsync(request, cancellationToken);

            if (result.Created)
            {
                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.Response.Id },
                    result.Response);
            }

            return Ok(result.Response);
        }
        catch (OrderValidationException exception)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid order",
                Detail = exception.Message,
                Status = StatusCodes.Status400BadRequest
            });
        }
    }

    [HttpGet("{id:int}", Name = nameof(GetById))]
    [ProducesResponseType<OrderDetailsResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderDetailsResponse>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        try
        {
            var order = await orderService.GetOrderByIdAsync(id, cancellationToken);
            return Ok(order);
        }
        catch (OrderNotFoundException exception)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Order not found",
                Detail = exception.Message,
                Status = StatusCodes.Status404NotFound
            });
        }
    }
}
