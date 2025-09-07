using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class DerslerController : ControllerBase
{
    private readonly OkulDbContext _context;
    private readonly IMapper _mapper;

    public DerslerController(OkulDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DersDto>>> GetAll()
    {
        var data = await _context.Dersler.ToListAsync();
        return Ok(_mapper.Map<List<DersDto>>(data));
    }

    [HttpPost]
    public async Task<IActionResult> Create(DersDto dto)
    {
        var entity = _mapper.Map<Ders>(dto);
        _context.Dersler.Add(entity);
        await _context.SaveChangesAsync();
        return Ok(entity);
    }
}
