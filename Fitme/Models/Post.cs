namespace MySocialApp.Models
{
    public class Post
    {
        public int Id { get; set; }
        public User User { get; set; }
        public string Image { get; set; }
        public string Caption { get; set; }
    }
}
