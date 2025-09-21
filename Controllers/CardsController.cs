using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PF_LAB3_BSIT31A2_BIANCA_DOLLENTE.Data;
using PF_LAB3_BSIT31A2_BIANCA_DOLLENTE.Models;
using System.Security.Claims;

namespace PF_LAB3_BSIT31A2_BIANCA_DOLLENTE.Controllers
{
  
    [Authorize]
    public class CardsController : Controller
    {
        private readonly GreedDbContext _context;

        public CardsController(GreedDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string searchString, CardRarity? rarityFilter, CardType? typeFilter)
        {
            
            var cards = _context.Cards.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                cards = cards.Where(c => c.Name.Contains(searchString));
            }

         
            if (rarityFilter.HasValue)
            {
                cards = cards.Where(c => c.Rarity == rarityFilter.Value);
            }


            if (typeFilter.HasValue)
            {
                cards = cards.Where(c => c.CardType == typeFilter.Value);
            }


            ViewBag.CurrentFilter = searchString;
            ViewBag.RarityFilter = rarityFilter;
            ViewBag.TypeFilter = typeFilter;

            return View(await cards.OrderBy(c => c.CardNumber).ToListAsync());
        }


        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var card = await _context.Cards
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (card == null)
            {
                return NotFound();
            }

            return View(card);
        }


        public IActionResult Create()
        {
 
            var card = new Card
            {
                CreatedByUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "unknown",
                CreatedDate = DateTime.Now
            };
            
            return View(card);
        }


        [HttpPost]
        //[ValidateAntiForgeryToken] // Temporarily disabled for debugging
        public async Task<IActionResult> Create([Bind("Name,Rarity,CardNumber,Description,CharacterImageUrl,CardType")] Card card)
        {
            // Set the current user as the creator and clear any validation errors for this field
            card.CreatedByUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "unknown";
            card.CreatedDate = DateTime.Now;
            
            // Clear model state errors for fields we're setting programmatically
            ModelState.Remove("CreatedByUserId");
            ModelState.Remove("CreatedDate");
            
            // Debug: Log model state
            foreach (var modelState in ModelState)
            {
                foreach (var error in modelState.Value.Errors)
                {
                    System.Diagnostics.Debug.WriteLine($"ModelState Error: {modelState.Key} - {error.ErrorMessage}");
                }
            }
            
            // Check if card number already exists
            var existingCard = await _context.Cards.FirstOrDefaultAsync(c => c.CardNumber == card.CardNumber);
            if (existingCard != null)
            {
                ModelState.AddModelError("CardNumber", "A card with this number already exists.");
            }

            if (ModelState.IsValid)
            {

                try
                {
                    _context.Add(card);
                    await _context.SaveChangesAsync();
                    
                    TempData["SuccessMessage"] = $"Card '{card.Name}' has been created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = $"Error creating card: {ex.Message}";
                    return View(card);
                }
            }
            
            // If we got this far, something failed, redisplay form
            var errors = new List<string>();
            foreach (var modelState in ModelState)
            {
                foreach (var error in modelState.Value.Errors)
                {
                    errors.Add($"{modelState.Key}: {error.ErrorMessage}");
                }
            }
            
            if (errors.Any())
            {
                TempData["ErrorMessage"] = $"Validation failed:\n{string.Join("\n", errors)}";
            }
            else
            {
                TempData["ErrorMessage"] = "Validation failed but no specific errors found. Please check all required fields.";
            }
            
            return View(card);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var card = await _context.Cards.FindAsync(id);
            if (card == null)
            {
                return NotFound();
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (card.CreatedByUserId != currentUserId)
            {
                TempData["ErrorMessage"] = "You can only edit cards that you created.";
                return RedirectToAction(nameof(Index));
            }

            return View(card);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Rarity,CardNumber,Description,CharacterImageUrl,CardType,CreatedByUserId,CreatedDate")] Card card)
        {
            if (id != card.Id)
            {
                return NotFound();
            }

            // Authorization check
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (card.CreatedByUserId != currentUserId)
            {
                TempData["ErrorMessage"] = "You can only edit cards that you created.";
                return RedirectToAction(nameof(Index));
            }

            // Check if card number is already taken by another card
            var existingCard = await _context.Cards.FirstOrDefaultAsync(c => c.CardNumber == card.CardNumber && c.Id != card.Id);
            if (existingCard != null)
            {
                ModelState.AddModelError("CardNumber", "A card with this number already exists.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Update the last modified timestamp
                    card.LastUpdated = DateTime.Now;
                    
                    _context.Update(card);
                    await _context.SaveChangesAsync();
                    
                    TempData["SuccessMessage"] = $"Card '{card.Name}' has been updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CardExists(card.Id))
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
            return View(card);
        }


        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var card = await _context.Cards
                .FirstOrDefaultAsync(m => m.Id == id);
                
            if (card == null)
            {
                return NotFound();
            }

            // TODO: Add authorization check for deletion
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (card.CreatedByUserId != currentUserId)
            {
                TempData["ErrorMessage"] = "You can only delete cards that you created.";
                return RedirectToAction(nameof(Index));
            }

            return View(card);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var card = await _context.Cards.FindAsync(id);
            
            if (card == null)
            {
                return NotFound();
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (card.CreatedByUserId != currentUserId)
            {
                TempData["ErrorMessage"] = "You can only delete cards that you created.";
                return RedirectToAction(nameof(Index));
            }

            _context.Cards.Remove(card);
            await _context.SaveChangesAsync();
            
            TempData["SuccessMessage"] = $"Card '{card.Name}' has been deleted successfully!";
            return RedirectToAction(nameof(Index));
        }


        private bool CardExists(int id)
        {
            return _context.Cards.Any(e => e.Id == id);
        }
    }
}
