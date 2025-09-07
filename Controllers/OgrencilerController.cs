using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class OgrencilerController : ControllerBase
{
    private readonly OkulDbContext _context;
    private readonly IMapper _mapper;
    public OgrencilerController(OkulDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
    [HttpGet]
    public async Task<ActionResult<IEnumerable<OgrenciDto>>> GetAll()
    {
        var ogrenciler = await _context.Ogrenciler.ToListAsync();
        return Ok(_mapper.Map<List<OgrenciDto>>(ogrenciler));
    }

    // [HttpGet]
    // public async Task<ActionResult<IEnumerable<Ogrenci>>> GetOgrenciler()
    // {
    //     return await _context.Ogrenciler.ToListAsync();
    // }

    [HttpGet("{id}")]
    public async Task<ActionResult<Ogrenci>> GetOgrenci(int id)
    {
        var ogrenci = await _context.Ogrenciler.FindAsync(id);
        if (ogrenci == null) return NotFound();
        return ogrenci;
    }

    // [HttpPost]
    // public async Task<ActionResult<Ogrenci>> PostOgrenci(Ogrenci ogrenci)
    // {
    //     _context.Ogrenciler.Add(ogrenci);
    //     await _context.SaveChangesAsync();
    //     return CreatedAtAction(nameof(GetOgrenci), new { id = ogrenci.Id }, ogrenci);
    // }
    [HttpPost]
    public async Task<ActionResult> Create(OgrenciCreateDto dto)
    {
        var ogrenci = _mapper.Map<Ogrenci>(dto);
         // Bu satırı ekle:
        ogrenci.DogumTarihi = ogrenci.DogumTarihi.ToUniversalTime();

        _context.Ogrenciler.Add(ogrenci);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), new { id = ogrenci.Id }, ogrenci);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutOgrenci(int id, Ogrenci ogrenci)
    {
        if (id != ogrenci.Id) return BadRequest();
        _context.Entry(ogrenci).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteOgrenci(int id)
    {
        var ogrenci = await _context.Ogrenciler.FindAsync(id);
        if (ogrenci == null) return NotFound();
        _context.Ogrenciler.Remove(ogrenci);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
