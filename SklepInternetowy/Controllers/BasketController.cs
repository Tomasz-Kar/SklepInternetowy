
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SklepInternetowy.Data;
using SklepInternetowy.Migrations;
using SklepInternetowy.Models;

public class BasketController : Controller
{

    private readonly SklepInternetowyContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    public BasketController(SklepInternetowyContext context, UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
        _context = context;
    }


    [Authorize]
    public async Task<IActionResult> Index()    
    {
        var userId = _userManager.GetUserId(User);
        var basketItems = await _context.BasketItem
            .Include(b => b.Product)
            .Where(b => b.UserId == userId)
            .ToListAsync();
        foreach(SklepInternetowy.Models.BasketItem item in basketItems)
        {
            //Do it when changing item stock?
            if(item.Quantity > item.Product.Stock)
            {
                TempData["StockInfo"] = "Ilość przedmiotów w magazynie się zmieniła, niektóre elementy w koszyku uległy zmianie.";
                SklepInternetowy.Models.BasketItem newItem = item;
                newItem.Quantity = item.Product.Stock;
                _context.BasketItem.Update(newItem);
            }
        }
        await _context.SaveChangesAsync();
        return View(basketItems);
    }

    [Authorize]
    public async Task<IActionResult> Finalize()
    {
        var userId = _userManager.GetUserId(User);
        var basketItems = await _context.BasketItem
            .Include(b => b.Product)
            .Where(b => b.UserId == userId)
            .ToListAsync();
        if (userId != null && basketItems.Any())
        {
            Order order = new Order
            {
                UserId = userId,
            };
            _context.Add(order);
            foreach (SklepInternetowy.Models.BasketItem item in basketItems)
            {
                if(item.Product.Stock < item.Quantity)
                {
                    TempData["Error"] = $"Nie ma wystarczająco {item.Product.Name} w magazynie.";
                    return RedirectToAction("Index");
                }
                item.Product.Stock -= item.Quantity;
                OrderItem orderItem = new OrderItem
                {
                    Order = order,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity
                };
                _context.Add(orderItem);
                _context.Remove(item);
            }
        }
        await _context.SaveChangesAsync();
        return View();
    }

    // POST: BASKETITEMS/Delete/5
    [Authorize]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int? id)
    {
        var userId = _userManager.GetUserId(User);
        var basketitem = await _context.BasketItem
            .FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);
        if (basketitem != null)
        {
            _context.BasketItem.Remove(basketitem);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize]
    [HttpPost, ActionName("UpdateQuantity")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateQuantity (int? id, int quantity)
    {
        var userId = _userManager.GetUserId(User);
        var basketitem = await _context.BasketItem
            .Include(b => b.Product)
            .FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);
        if (basketitem != null)
        {
            if (quantity <= 0)
            {
                _context.BasketItem.Remove(basketitem);
            }
            else if (quantity > basketitem.Product.Stock)
            {
                var stock = basketitem.Product.Stock;
                TempData["StockError"] = $"Zostało tylko {stock} sztuk {basketitem.Product.Name} w magazynie.";
                var newBasketItem = basketitem;
                newBasketItem.Quantity = basketitem.Product.Stock;
                _context.BasketItem.Update(newBasketItem);
            }
            else
            {
                var newBasketItem = basketitem;
                newBasketItem.Quantity = quantity;
                _context.BasketItem.Update(newBasketItem);
            }
        }
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    //private bool BasketItemExists(int? id)
    //{
    //    return _context.BasketItem.Any(e => e.Id == id);
    //}
}