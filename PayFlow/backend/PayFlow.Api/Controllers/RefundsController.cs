using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PayFlow.Api.Data;
using PayFlow.Api.DTOs;
using PayFlow.Api.Models;

namespace PayFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RefundsController : ControllerBase
{
    private readonly AppDbContext _db;
    public RefundsController(AppDbContext db) => _db = db;

    private int CurrentUserId()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return int.Parse(sub!);
    }

    [HttpPost]
    public async Task<ActionResult<RefundResponse>> RequestRefund(RefundRequest req)
    {
        if (req.Amount <= 0) return BadRequest("Amount must be > 0.");

        var uid = CurrentUserId();
        var payment = await _db.Payments.SingleOrDefaultAsync(p => p.Id == req.PaymentId && p.UserId == uid);
        if (payment is null) return NotFound("Payment not found.");

        if (payment.Status == "Refunded")
            return BadRequest("Payment already refunded.");

        if (req.Amount > payment.Amount)
            return BadRequest("Refund amount cannot exceed payment amount.");

        var refund = new Refund
        {
            PaymentId = payment.Id,
            Amount = decimal.Round(req.Amount, 2),
            Status = "Completed"
        };

        _db.Refunds.Add(refund);

        _db.Transactions.Add(new Transaction
        {
            PaymentId = payment.Id,
            Type = "Refund",
            Status = "Succeeded",
            Notes = "Demo refund completed"
        });

        if (refund.Amount == payment.Amount)
            payment.Status = "Refunded";

        await _db.SaveChangesAsync();

        return Ok(new RefundResponse(refund.Id, refund.PaymentId, refund.Amount, refund.Status, refund.CreatedUtc));
    }

    [HttpGet("mine")]
    public async Task<ActionResult<List<RefundResponse>>> ListMine()
    {
        var uid = CurrentUserId();
        var list = await _db.Refunds
            .Where(r => r.Payment!.UserId == uid)
            .OrderByDescending(r => r.CreatedUtc)
            .Select(r => new RefundResponse(r.Id, r.PaymentId, r.Amount, r.Status, r.CreatedUtc))
            .ToListAsync();

        return Ok(list);
    }
}
