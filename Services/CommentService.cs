using APIinlamning1.Data;
using APIinlamning1.Dtos;
using APIinlamning1.Models;
using APIinlamning1.Services.Interfaces;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace APIinlamning1.Services;

public class CommentService : ICommentService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public CommentService(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<IEnumerable<CommentDto>> GetAllAsync()
    {
        var comments = await _context.Comments.ToListAsync();
        return _mapper.Map<IEnumerable<CommentDto>>(comments);
    }

    public async Task<CommentDto?> GetByIdAsync(int id)
    {
        var comment = await _context.Comments.FindAsync(id);
        return comment is null ? null : _mapper.Map<CommentDto>(comment);
    }

    public async Task<CommentDto> CreateAsync(CreateCommentDto dto)
    {
        var comment = _mapper.Map<Comment>(dto);
        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();
        return _mapper.Map<CommentDto>(comment);
    }

    public async Task<bool> UpdateAsync(int id, UpdateCommentDto dto)
    {
        var comment = await _context.Comments.FindAsync(id);
        if (comment is null) return false;

        comment.Content = dto.Content;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var comment = await _context.Comments.FindAsync(id);
        if (comment is null) return false;

        _context.Comments.Remove(comment);
        await _context.SaveChangesAsync();
        return true;
    }
}
