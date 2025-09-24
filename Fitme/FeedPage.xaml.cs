public partial class FeedPage : ContentPage
{
    public FeedPage()
    {
        InitializeComponent();
        BindingContext = new { Posts = MockDataService.GetPosts() };
    }
}
