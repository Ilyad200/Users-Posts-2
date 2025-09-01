using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ДЗ_15._По_вариантам.Model;

namespace ДЗ_15._По_вариантам.Pages.Users
{
    public class UsersModel : PageModel
    {
        // менедждер для работы с БД
        private readonly ApplicationDbContext _db;

        public UsersModel(ApplicationDbContext db)
        {
            _db = db;
        }

        // свойства модели страницы Categories/Index
        public List<User> Users { get; private set; } = new();
        public string test = "";

        public async Task OnGet()
        {
            Users = await _db.Users.ToListAsync();
        }

        public async Task OnPost(string name)
        {
            if (name == null)
            {
                return;
            }
            User newUser = new User() { Name = name };
            await _db.Users.AddAsync(newUser);
            await _db.SaveChangesAsync();

            Users = await _db.Users.ToListAsync();
        }
    }
}
