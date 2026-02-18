using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RandomQuoteApi.Data;
using RandomQuoteApi.Models;

namespace RandomQuoteApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QuotesController : ControllerBase
{
    private readonly AppDbContext _context;

    public QuotesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/quotes
    [HttpGet]
    public async Task<ActionResult<IEnumerable<QuoteDto>>> GetQuotes()
    {
        var quotes = await _context.Quotes
            .Include(q => q.Category)
            .Select(q => new QuoteDto
            {
                Id = q.Id,
                Text = q.Text,
                Author = q.Author,
                Category = q.Category!.Name
            })
            .ToListAsync();

        return Ok(quotes);
    }

    // GET: api/quotes?category=funny
    [HttpGet("filter")]
    public async Task<ActionResult<IEnumerable<QuoteDto>>> GetQuotesByCategory([FromQuery] string category)
    {
        var quotes = await _context.Quotes
            .Include(q => q.Category)
            .Where(q => q.Category!.Name.ToLower() == category.ToLower())
            .Select(q => new QuoteDto
            {
                Id = q.Id,
                Text = q.Text,
                Author = q.Author,
                Category = q.Category!.Name
            })
            .ToListAsync();

        return Ok(quotes);
    }

    // GET: api/quotes/5
    [HttpGet("{id}")]
    public async Task<ActionResult<QuoteDto>> GetQuote(int id)
    {
        var quote = await _context.Quotes
            .Include(q => q.Category)
            .FirstOrDefaultAsync(q => q.Id == id);

        if (quote == null)
        {
            return NotFound();
        }

        return Ok(new QuoteDto
        {
            Id = quote.Id,
            Text = quote.Text,
            Author = quote.Author,
            Category = quote.Category!.Name
        });
    }

    // POST: api/quotes
    [HttpPost]
    public async Task<ActionResult<QuoteDto>> CreateQuote(CreateQuoteDto createDto)
    {
        // Find or create category
        var category = await _context.Categories
            .FirstOrDefaultAsync(c => c.Name.ToLower() == createDto.Category.ToLower());

        if (category == null)
        {
            category = new Category { Name = createDto.Category.ToLower() };
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
        }

        var quote = new Quote
        {
            Text = createDto.Text,
            Author = createDto.Author,
            CategoryId = category.Id
        };

        _context.Quotes.Add(quote);
        await _context.SaveChangesAsync();

        var quoteDto = new QuoteDto
        {
            Id = quote.Id,
            Text = quote.Text,
            Author = quote.Author,
            Category = category.Name
        };

        return CreatedAtAction(nameof(GetQuote), new { id = quote.Id }, quoteDto);
    }

    // DELETE: api/quotes/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteQuote(int id)
    {
        var quote = await _context.Quotes.FindAsync(id);
        if (quote == null)
        {
            return NotFound();
        }

        _context.Quotes.Remove(quote);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}