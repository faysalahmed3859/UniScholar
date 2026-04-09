using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StamfordLearnHub.Data;
using System.Security.Claims;
using System.Threading.Tasks;
using StamfordLearnHub.Data; 
using StamfordLearnHub.Models;
using System.Linq;

public class NotificationsViewComponent : ViewComponent
{
    private readonly ApplicationDbContext _context;

    public NotificationsViewComponent(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var userId = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);

        var notifications = await _context.Notifications
            .Where(n => n.UserId == userId && !n.IsRead)
            .OrderByDescending(n => n.DateCreated)
            .Take(5)
            .ToListAsync();

        return View(notifications);
    }
}
