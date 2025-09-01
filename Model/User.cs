namespace ДЗ_15._По_вариантам.Model
{
    public class User
    {
        public long Id { get; set; }
        public string Name { get; set; }

        public HashSet<Post> Posts { get; set; }

        public User() { }
    }
}
