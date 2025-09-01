using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ДЗ_15._По_вариантам.Model;

namespace ДЗ_15._По_вариантам.Pages.Users
{
    public class EditModel : PageModel
    {
        // менедждер для работы с БД
        private readonly ApplicationDbContext _db;

        public EditModel(ApplicationDbContext db)
        {
            _db = db;
        }

        public string? Error = null;
        public User? User;

        public async Task OnGet(int id)
        {
            Error = null;
            User = _db.Users.FirstOrDefault(u => u.Id == id);
        }

        public async Task OnPost(int id, string name)
        {
            Error = null;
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

            User.Name = name;

            await _db.SaveChangesAsync();

            Redirect();
        }

        public IActionResult Redirect()
        {
            return RedirectToPage("/Users/Index");
        }
    }
}
