using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ДЗ_15._По_вариантам.Model;

namespace ДЗ_15._По_вариантам.Pages.Users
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
        public string? Name = "";
        public List<Post>? Posts = null;

        public User? User;
        public void OnGet(int id)
        {
            User = _db.Users.FirstOrDefault(u => u.Id == id);
            Name = User.Name;
            Posts = _db.Posts.Where(p => p.UserId == id).ToList();
        }
        public void OnPost(int id)
        {
        }
    }
}
