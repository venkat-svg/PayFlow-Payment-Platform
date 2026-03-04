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
public class PaymentsController : ControllerBase
{
    private readonly AppDbContext _db;
    public PaymentsController(AppDbContext db) => _db = db;

    private int CurrentUserId()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return int.Parse(sub!);
    }

    [HttpPost]
    public async Task<ActionResult<PaymentResponse>> Create(PaymentCreateRequest req)
    {
        if (req.Amount <= 0) return BadRequest("Amount must be > 0.");
        if (string.IsNullOrWhiteSpace(req.Currency)) return BadRequest("Currency required.");
        if (string.IsNullOrWhiteSpace(req.IdempotencyKey)) return BadRequest("IdempotencyKey required.");

        var uid = CurrentUserId();
        var idem = req.IdempotencyKey.Trim();

        var existing = await _db.Payments
            .SingleOrDefaultAsync(p => p.UserId == uid && p.IdempotencyKey == idem);

        if (existing is not null)
            return Ok(new PaymentResponse(existing.Id, existing.Amount, existing.Currency, existing.Status, existing.IdempotencyKey, existing.CreatedUtc));

        var payment = new Payment
        {
            UserId = uid,
            Amount = decimal.Round(req.Amount, 2),
            Currency = req.Currency.Trim().ToUpperInvariant(),
            Status = "Succeeded",
            IdempotencyKey = idem
        };

        _db.Payments.Add(payment);

        _db.Transactions.Add(new Transaction
        {
            Payment = payment,
            Type = "Charge",
            Status = "Succeeded",
            Notes = "Demo charge succeeded"
        });

        await _db.SaveChangesAsync();

        return Ok(new PaymentResponse(payment.Id, payment.Amount, payment.Currency, payment.Status, payment.IdempotencyKey, payment.CreatedUtc));
    }

    [HttpGet]
    public async Task<ActionResult<List<PaymentResponse>>> ListMine()
    {
        var uid = CurrentUserId();
        var list = await _db.Payments
            .Where(p => p.UserId == uid)
            .OrderByDescending(p => p.CreatedUtc)
            .Select(p => new PaymentResponse(p.Id, p.Amount, p.Currency, p.Status, p.IdempotencyKey, p.CreatedUtc))
            .ToListAsync();

        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<object>> Get(int id)
    {
        var uid = CurrentUserId();
        var p = await _db.Payments
            .Include(x => x.Transactions)
            .Include(x => x.Refunds)
            .SingleOrDefaultAsync(x => x.Id == id && x.UserId == uid);

        if (p is null) return NotFound();

        return Ok(new
        {
            p.Id,
            p.Amount,
            p.Currency,
            p.Status,
            p.IdempotencyKey,
            p.CreatedUtc,
            Transactions = p.Transactions
                .OrderByDescending(t => t.CreatedUtc)
                .Select(t => new { t.Id, t.Type, t.Status, t.Notes, t.CreatedUtc }),
            Refunds = p.Refunds
                .OrderByDescending(r => r.CreatedUtc)
                .Select(r => new { r.Id, r.Amount, r.Status, r.CreatedUtc })
        });
    }
}
