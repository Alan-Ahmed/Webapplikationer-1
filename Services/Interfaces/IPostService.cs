public interface IPostService
{
    Task<IEnumerable<PostDto>> GetAllAsync(string? filter, string? sort, int page, int pageSize);
    Task<PostDto?> GetByIdAsync(int id);
    Task<PostDto> CreateAsync(CreatePostDto dto);
    Task<bool> UpdateAsync(int id, UpdatePostDto dto);
    Task<bool> DeleteAsync(int id);
}