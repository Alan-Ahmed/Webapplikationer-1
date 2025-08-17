using APIinlamning1.Data;
using APIinlamning1.Models;
using Bogus;
using Microsoft.EntityFrameworkCore;

namespace APIinlamning1.Seeding;

public class Seeder : ISeeder
{
    private readonly AppDbContext _context;

    public Seeder(AppDbContext context)
    {
        _context = context;
    }

    public async Task SeedAsync()
    {
        if (await _context.Users.AnyAsync()) return;

        var userFaker = new Faker<User>()
            .RuleFor(u => u.Name, f => f.Name.FullName())
            .RuleFor(u => u.Email, f => f.Internet.Email());

        var users = userFaker.Generate(5);
        _context.Users.AddRange(users);
        await _context.SaveChangesAsync();

        var postFaker = new Faker<Post>()
            .RuleFor(p => p.Title, f => f.Lorem.Sentence())
            .RuleFor(p => p.Content, f => f.Lorem.Paragraph())
            .RuleFor(p => p.CreatedAt, f => f.Date.Recent())
            .RuleFor(p => p.UserId, f => f.PickRandom(users).Id);

        var posts = postFaker.Generate(10);
        _context.Posts.AddRange(posts);
        await _context.SaveChangesAsync();

        var commentFaker = new Faker<Comment>()
            .RuleFor(c => c.Content, f => f.Lorem.Sentences(1))
            .RuleFor(c => c.CreatedAt, f => f.Date.Recent())
            .RuleFor(c => c.PostId, f => f.PickRandom(posts).Id);

        var comments = commentFaker.Generate(20);
        _context.Comments.AddRange(comments);
        await _context.SaveChangesAsync();
    }
}
