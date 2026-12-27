
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SklepInternetowy.Models;
using SklepInternetowy.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

public class ProductsController : Controller
{
    private readonly SklepInternetowyContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public ProductsController(SklepInternetowyContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // GET: PRODUCTS
    [AllowAnonymous]
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Products.ToListAsync());
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddToBasket(int productId)
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null) {
            return Challenge();
         }

        var product = await _context.Products
            .FirstOrDefaultAsync(m => m.Id == productId);
        if (product == null)
        {
            return NotFound();
        }
        if (product.Stock <= 0)
        {
            TempData["ErrorMessage"] = $"Nie ma wystarczająco {product.Name} w magazynie.";
            return RedirectToAction("Index");
        }
        var basketItem = await _context.BasketItem
            .FirstOrDefaultAsync(b => 
            b.ProductId == productId &&
            b.UserId == userId);
        if (basketItem == null)
        {
            basketItem = new BasketItem
            {
                UserId = userId,
                ProductId = productId,
                Product = product,
                Quantity = 1
            };
            _context.BasketItem.Add(basketItem);
        }
        else if(basketItem.Quantity >= product.Stock)
        {
            TempData["ErrorMessage"] = $"Masz już {basketItem.Quantity} {product.Name} w koszyku. Nie ma wystarczająco w magazynie.";
            return RedirectToAction("Index");
        }
        else
        {
            basketItem.Quantity++;
        }
        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    // GET: PRODUCTS/Details/5
    [AllowAnonymous]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var product = await _context.Products
            .FirstOrDefaultAsync(m => m.Id == id);
        if (product == null)
        {
            return NotFound();
        }
        return View(product);
    }

    // GET: PRODUCTS/Create
    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        return View();
    }

    // POST: PRODUCTS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([Bind("Id,Name,Description,Price,Stock")] Product product)
    {
        if (ModelState.IsValid)
        {
            _context.Add(product);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(product);
    }

    // GET: PRODUCTS/Edit/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var product = await _context.Products.FindAsync(id);
        if (product == null)
        {
            return NotFound();
        }
        return View(product);
    }

    // POST: PRODUCTS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Name,Description,Price,Stock")] Product product)
    {
        if (id != product.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(product);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductExists(product.Id))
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
        return View(product);
    }

    // GET: PRODUCTS/Delete/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var product = await _context.Products
            .FirstOrDefaultAsync(m => m.Id == id);
        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }

    // POST: PRODUCTS/Delete/5
    [Authorize(Roles = "Admin")]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product != null)
        {
            _context.Products.Remove(product);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ProductExists(int? id)
    {
        return _context.Products.Any(e => e.Id == id);
    }
}
