using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ДЗ_15._По_вариантам.Model;

namespace ДЗ_15._По_вариантам.Pages.Posts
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
        public Post? Post;
        public void OnGet(int id)
        {
            Error = "";
            Post = _db.Posts.FirstOrDefault(p => p.Id == id);
        }

        public async Task OnPost(int id, string description)
        {
            if (string.IsNullOrEmpty(description))
            {
                Error = "Текст поста не может быть пустым";
                return;
            }

            Error = "";
            Post = _db.Posts.FirstOrDefault(p => p.Id == id);

            if (Post == null)
            {
                Error = $"Пост с Id {id} не найден";
                return;
            }

            _db.Posts.Remove(Post);

            await _db.SaveChangesAsync();
        }
    }
}
