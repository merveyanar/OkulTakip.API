using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class OgretmenlerController : ControllerBase
{
    private readonly OkulDbContext _context;
    private readonly IMapper _mapper;

    public OgretmenlerController(OkulDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<OgretmenDto>>> GetAll()
    {
        var data = await _context.Ogretmenler.ToListAsync();
        return Ok(_mapper.Map<List<OgretmenDto>>(data));
    }

    [HttpPost]
    public async Task<IActionResult> Create(OgretmenDto dto)
    {
        var entity = _mapper.Map<Ogretmen>(dto);
        _context.Ogretmenler.Add(entity);
        await _context.SaveChangesAsync();
        return Ok(entity);
    }
}
