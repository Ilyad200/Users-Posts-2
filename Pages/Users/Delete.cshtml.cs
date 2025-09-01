using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ДЗ_15._По_вариантам.Model;

namespace ДЗ_15._По_вариантам.Pages.Users
{
    public class DeleteModel : PageModel
    {
        // менедждер для работы с БД
        private readonly ApplicationDbContext _db;

        public DeleteModel(ApplicationDbContext db)
        {
            _db = db;
        }

        public string? Error = "";
        public User? User;
        public void OnGet(int id)
        {
            Error = "";
            User = _db.Users.FirstOrDefault(u => u.Id == id);
        }

        public async Task OnPost(int id, string name)
        {
            Error = "";
            User = _db.Users.FirstOrDefault(u => u.Id == id);

            if (string.IsNullOrEmpty(name))
            {
                return;
            }
            if (User == null)
            {
                Error = $"Пользователь с Id {id} не найден";
                return;
            }

            List<Post> posts = _db.Posts.Where(p => p.UserId == id).ToList();
            for(int i = 0; i < posts.Count; i++)
            {
                _db.Posts.Remove(posts[i]);
            }

            _db.Users.Remove(User);

            await _db.SaveChangesAsync();
        }
    }
}
