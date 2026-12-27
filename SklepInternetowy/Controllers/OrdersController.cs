
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SklepInternetowy.Data;
using SklepInternetowy.Models;

[Authorize]
public class OrdersController : Controller
{
    public enum SortType
    {
        Ascending,
        Descending
    }
    private readonly SklepInternetowyContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public OrdersController(SklepInternetowyContext context, UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
        _context = context;
    }

    // GET: ORDERS
    public async Task<IActionResult> Index(Order.OrderStatus? statusFilter, SortType? dataOrder)    
    {
        ViewData["CurrentStatusFilter"] = statusFilter;
        ViewData["CurrentSort"] = dataOrder;
        ViewData["DateSortParm"] = dataOrder == SortType.Ascending ? SortType.Descending : SortType.Ascending;
        var userId = _userManager.GetUserId(User);
        var orders = _context.Orders
            .Where(b => b.UserId == userId);
        if (statusFilter != null)
        {
            orders = orders.Where(o => o.Status == statusFilter);
        }
        if (dataOrder != null)
        {
            if (dataOrder == SortType.Ascending)
            {
                orders = orders.OrderBy(o => o.CreatedAt);
            }
            else
            {
                orders = orders.OrderByDescending(o => o.CreatedAt);
            }
        }
        var result = await orders.ToListAsync();
        return View(result);
    }

    // GET: ORDERS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        var userId = _userManager.GetUserId(User);
        if (id == null)
        {
            return NotFound();
        }

        var order = await _context.Orders
            .FirstOrDefaultAsync(o => o.Id == id && o.UserId==userId);
        if (order == null)
        {
            return NotFound();
        }
        var orderItems = await _context.OrderItems
            .Where(o => o.OrderId == order.Id)
            .Include(o => o.Product)
            .ToListAsync();
        OrderDetailsViewModel result = new OrderDetailsViewModel
        { Order = order, Items = orderItems };
        return View(result);
    }
}
