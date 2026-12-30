
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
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
        _context = context;
        _userManager = userManager;
    }

    // GET: ORDERS
    public async Task<IActionResult> Index(string mailFilter, Order.OrderStatus? statusFilter, SortType? dataOrder)    
    {
        ViewData["CurrentMailFilter"] = mailFilter;
        ViewData["CurrentStatusFilter"] = statusFilter;
        ViewData["CurrentSort"] = dataOrder;
        ViewData["DateSortParm"] = dataOrder == SortType.Ascending ? SortType.Descending : SortType.Ascending;
        var orders = from o in _context.Orders select o;
        if(User.IsInRole("Admin"))
            {
            orders = orders.Include(o => o.User);
        }
        else
        {
            var userId = _userManager.GetUserId(User);
            orders = orders.Where(o => o.UserId == userId);
        }

        if (!String.IsNullOrEmpty(mailFilter) && User.IsInRole("Admin"))
        {
            orders = orders.Where(o => o.User.Email == mailFilter);
        }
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

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> ChangeStatus(int? id, Order.OrderStatus status)
    {
        if(id==null)
        {
            return NotFound();
        }
        Order? order = await _context.Orders
            .FirstOrDefaultAsync(o => o.Id == id);
        if (order == null)
        {
            return NotFound();
        }
        order.Status = status;
        _context.Orders.Update(order);
        await _context.SaveChangesAsync();
        return RedirectToAction("Details", new {id});
    }

    // GET: ORDERS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var order = await _context.Orders
            .FirstOrDefaultAsync(m => m.Id == id);
        if (order == null)
        {
            return NotFound();
        }
        if(!User.IsInRole("Admin"))
        {
            var userId = _userManager.GetUserId(User);
            if(order.UserId != userId)
            {
                return NotFound();
            }
        }
        var orderItems = await _context.OrderItems
            .Where(o => o.OrderId == order.Id)
            .Include(o => o.Order.User)
            .Include (o => o.Product)
            .ToListAsync();
        if (!orderItems.Any())
        {
            return NotFound();
        }
        OrderDetailsViewModel result = new OrderDetailsViewModel
        { Order = order, Items = orderItems };
        return View(result);
    }

    //// GET: ORDERS/Create
    //public IActionResult Create()
    //{
    //    return View();
    //}

    //// POST: ORDERS/Create
    //// To protect from overposting attacks, enable the specific properties you want to bind to.
    //// For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    //[HttpPost]
    //[ValidateAntiForgeryToken]
    //public async Task<IActionResult> Create([Bind("Id,UserId,User,CreatedAt,Status")] Order order)
    //{
    //    if (ModelState.IsValid)
    //    {
    //        _context.Add(order);
    //        await _context.SaveChangesAsync();
    //        return RedirectToAction(nameof(Index));
    //    }
    //    return View(order);
    //}


    // GET: ORDERS/Delete/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var order = await _context.Orders
            .FirstOrDefaultAsync(m => m.Id == id);
        if (order == null)
        {
            return NotFound();
        }

        return View(order);
    }

    // POST: ORDERS/Delete/5
    [Authorize(Roles = "Admin")]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var order = await _context.Orders.FindAsync(id);
        if(order == null)
            return NotFound();
        var orderItems = await _context.OrderItems
            .Where(o => o.OrderId == order.Id)
            .Include(o => o.Product)
            .ToListAsync();

        if (orderItems.Any())
        {
            foreach (var item in orderItems)
            {
                item.Product.Stock += item.Quantity;
                _context.OrderItems.Remove(item);
            }
        }
        if (order != null)
        {
            _context.Orders.Remove(order);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
