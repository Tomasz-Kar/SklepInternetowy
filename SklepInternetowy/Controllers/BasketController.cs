
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SklepInternetowy.Data;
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

    // GET: BASKETITEMS
    [Authorize]
    public async Task<IActionResult> Index()    
    {
        var userId = _userManager.GetUserId(User);
        var basketItems = await _context.BasketItem
            .Include(b => b.Product)
            .Where(b => b.UserId == userId)
            .ToListAsync();
        return View(basketItems);
    }

    // GET: BASKETITEMS/Edit/5
    [Authorize]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }
        var userId = _userManager.GetUserId(User);
        var basketitem = await _context.BasketItem
            .FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);
        if (basketitem == null)
        {
            return NotFound();
        }
        return View(basketitem);
    }

    // POST: BASKETITEMS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,UserId,ProductId,Quantity")] BasketItem basketitem)
    {
        var userId = _userManager.GetUserId(User);
        if (id != basketitem.Id || userId != basketitem.UserId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(basketitem);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BasketItemExists(basketitem.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(basketitem);
    }

    // GET: BASKETITEMS/Delete/5
    //[Authorize]
    //public async Task<IActionResult> Delete(int? id)
    //{
    //    if (id == null)
    //    {
    //        return NotFound();
    //    }
    //    var userId = _userManager.GetUserId(User);
    //    var basketitem = await _context.BasketItem
    //        .FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);
    //    if (basketitem == null)
    //    {
    //        return NotFound();
    //    }

    //    return View(basketitem);
    //}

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
            .FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);
        if (basketitem != null)
        {
            var newBasketItem = basketitem;
            newBasketItem.Quantity = quantity;
            _context.BasketItem.Update(newBasketItem);
        }
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool BasketItemExists(int? id)
    {
        return _context.BasketItem.Any(e => e.Id == id);
    }
}
