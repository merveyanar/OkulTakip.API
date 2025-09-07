using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class OgrenciNotlarController : ControllerBase
{
    private readonly OkulDbContext _context;
    private readonly IMapper _mapper;

    public OgrenciNotlarController(OkulDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    // 1. Not Ekle veya Güncelle
    [HttpPost]
    public async Task<IActionResult> AddOrUpdate(OgrenciDersDto dto)
    {
        var ogrenciDers = await _context.OgrenciDersler
            .FirstOrDefaultAsync(x => x.OgrenciId == dto.OgrenciId && x.DersId == dto.DersId);

        if (ogrenciDers == null)
        {
            // Not kaydı yoksa ekle
            ogrenciDers = _mapper.Map<OgrenciDers>(dto);
            _context.OgrenciDersler.Add(ogrenciDers);
        }
        else
        {
            // Not varsa güncelle
            ogrenciDers.Not = dto.Not;
            _context.OgrenciDersler.Update(ogrenciDers);
        }

        await _context.SaveChangesAsync();
        return Ok(_mapper.Map<OgrenciDersDto>(ogrenciDers));
    }

    // 2. Belirli Öğrencinin Tüm Notları
    [HttpGet("ogrenci/{ogrenciId}")]
    public async Task<IActionResult> GetOgrenciNotlari(int ogrenciId)
    {
        var notlar = await _context.OgrenciDersler
            .Include(x => x.Ders)
            .Where(x => x.OgrenciId == ogrenciId)
            .Select(x => new
            {
                x.Ders.Ad,
                x.Not
            })
            .ToListAsync();

        return Ok(notlar);
    }

    // 3. Ortalama Hesapla
    [HttpGet("ortalama/{ogrenciId}")]
    public async Task<IActionResult> GetOrtalama(int ogrenciId)
    {
        var ortalama = await _context.OgrenciDersler
            .Where(x => x.OgrenciId == ogrenciId && x.Not.HasValue)
            .AverageAsync(x => x.Not.Value);

        return Ok(new { Ortalama = Math.Round(ortalama, 2) });
    }
}
