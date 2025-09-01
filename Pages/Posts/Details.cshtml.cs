using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ДЗ_15._По_вариантам.Model;

namespace ДЗ_15._По_вариантам.Pages.Posts
{
    public class DetailsModel : PageModel
    {
        // менедждер для работы с БД
        private readonly ApplicationDbContext _db;

        public DetailsModel(ApplicationDbContext db)
        {
            _db = db;
        }

        public string? Error = "";
        public string? Desc = "";
        public DateTime? Date = null;
        public User? User = null;

        public Post? Post;
        public void OnGet(int id)
        {
            Post = _db.Posts.FirstOrDefault(p => p.Id == id);
            Desc = Post!.Description;
            Date = Post.Date;
            User = _db.Users.FirstOrDefault(u => u.Id == Post.UserId);
        }
        public void OnPost(int id)
        {
        }
    }
}
