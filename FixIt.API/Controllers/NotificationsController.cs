using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FixIt.API.Data;
using FixIt.API.Models;

namespace FixIt.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class NotificationsController : ControllerBase
{
    private readonly FixItDbContext _context;

    public NotificationsController(FixItDbContext context)
    {
        _context = context;
    }

    private int? GetUserId()
    {
        var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(idStr, out int id) ? id : null;
    }

    // GET : api/Notifications (Récupérer les notifications de l'utilisateur connecté)
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Notification>>> GetMesNotifications()
    {
        var userId = GetUserId();
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        return await _context.Notifications
            .Where(n => n.UtilisateurId == userId.Value)
            .OrderByDescending(n => n.DateCreation)
            .Take(30)
            .ToListAsync();
    }

    // PUT : api/Notifications/5/lire (et alias /read)
    [HttpPut("{id}/lire")]
    [HttpPut("{id}/read")]
    public async Task<IActionResult> MarquerCommeLue(int id)
    {
        var userId = GetUserId();
        if (!userId.HasValue) return Unauthorized();

        var notif = await _context.Notifications
            .FirstOrDefaultAsync(n => n.Id == id && n.UtilisateurId == userId.Value);

        if (notif == null)
        {
            return NotFound(new { message = "Notification introuvable." });
        }

        notif.EstLue = true;
        await _context.SaveChangesAsync();

        return Ok(notif);
    }

    // PUT : api/Notifications/tout-lire (et alias /read-all)
    [HttpPut("tout-lire")]
    [HttpPut("read-all")]
    public async Task<IActionResult> ToutMarquerCommeLu()
    {
        var userId = GetUserId();
        if (!userId.HasValue) return Unauthorized();

        var nonLues = await _context.Notifications
            .Where(n => n.UtilisateurId == userId.Value && !n.EstLue)
            .ToListAsync();

        foreach (var n in nonLues)
        {
            n.EstLue = true;
        }

        await _context.SaveChangesAsync();

        return Ok(new { message = "Toutes les notifications ont été marquées comme lues." });
    }
}
