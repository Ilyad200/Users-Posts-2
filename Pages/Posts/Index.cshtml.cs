using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ДЗ_15._По_вариантам.Model;

namespace ДЗ_15._По_вариантам.Pages.Posts
{
    public class IndexModel : PageModel
    {
        // менедждер для работы с БД
        private readonly ApplicationDbContext _db;

        public IndexModel(ApplicationDbContext db)
        {
            _db = db;
        }

        public List<Post> Posts { get; private set; } = new();
        public string test = "";

        public async Task OnGet()
        {
            Posts = await _db.Posts.ToListAsync();
        }

        public async Task OnPost(int userId, string description)
        {
            if (description == null || userId <= 0)
            {
                return;
            }
            Post newPost = new Post() { Description = description, Date = DateTime.Now, UserId = userId };
            await _db.Posts.AddAsync(newPost);
            await _db.SaveChangesAsync();

            Posts = await _db.Posts.ToListAsync();
        }
    }
}
