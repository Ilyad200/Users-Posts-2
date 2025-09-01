using System.ComponentModel.DataAnnotations.Schema;

namespace ДЗ_15._По_вариантам.Model
{
    public class Post
    {
        public long Id { get; set; }
        public string Description { get; set; }
        public DateTime Date { get; set; }


        public long UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public User? User { get; set; }

        public Post() { }
    }
}
