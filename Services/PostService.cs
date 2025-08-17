using APIinlamning1.Data;
using APIinlamning1.Models;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

public class PostService : IPostService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public PostService(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<IEnumerable<PostDto>> GetAllAsync(string? filter, string? sort, int page, int pageSize)
    {
        var query = _context.Posts.Include(p => p.User).Include(p => p.Comments).AsQueryable();

        if (!string.IsNullOrEmpty(filter))
            query = query.Where(p => p.Title.Contains(filter));

        query = sort == "desc"
            ? query.OrderByDescending(p => p.CreatedAt)
            : query.OrderBy(p => p.CreatedAt);

        var posts = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return _mapper.Map<List<PostDto>>(posts);
    }

    public async Task<PostDto?> GetByIdAsync(int id)
    {
        var post = await _context.Posts.Include(p => p.User).Include(p => p.Comments)
                                       .FirstOrDefaultAsync(p => p.Id == id);
        return _mapper.Map<PostDto?>(post);
    }

    public async Task<PostDto> CreateAsync(CreatePostDto dto)
    {
        var post = _mapper.Map<Post>(dto);
        _context.Posts.Add(post);
        await _context.SaveChangesAsync();
        return _mapper.Map<PostDto>(post);
    }

    public async Task<bool> UpdateAsync(int id, UpdatePostDto dto)
    {
        var post = await _context.Posts.FindAsync(id);
        if (post == null) return false;
        _mapper.Map(dto, post);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var post = await _context.Posts.FindAsync(id);
        if (post == null) return false;
        _context.Posts.Remove(post);
        await _context.SaveChangesAsync();
        return true;
    }
}