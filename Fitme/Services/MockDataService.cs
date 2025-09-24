using MySocialApp.Models;
using Windows.System;

namespace MySocialApp.Services
{
    public static class MockDataService
    {
        public static List<User> Users = new()
        {
            new User { Id=1, Username="user1", Avatar="user1.png" },
            new User { Id=2, Username="user2", Avatar="user2.png" }
        };

        public static List<Post> GetPosts() => new()
        {
            new Post { Id=1, User=Users[0], Image="post1.jpg", Caption="Morning workout!" },
            new Post { Id=2, User=Users[1], Image="post2.jpg", Caption="Cycling time 🚴" }
        };
    }
}
