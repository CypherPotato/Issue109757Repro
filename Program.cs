using Microsoft.EntityFrameworkCore;

Console.WriteLine("Hello, world!");

using (var db = new AppDbContext())
{
    db.Database.Migrate();

    // the line below should throw
    var posts = await db.BlogPosts
        .Where(bp => new BlogPostState[] { BlogPostState.Published, BlogPostState.Archived }
            .Contains(bp.State))
        .ToListAsync();
}

class AppDbContext : DbContext
{
    public DbSet<BlogPost> BlogPosts => Set<BlogPost>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=app.db");
    }
}

class BlogPost
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public BlogPostState State { get; set; } = BlogPostState.Draft;
}

enum BlogPostState
{
    Draft,
    Published,
    Archived
}