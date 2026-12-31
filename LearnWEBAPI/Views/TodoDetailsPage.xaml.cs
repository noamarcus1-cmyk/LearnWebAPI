using LearnWebAPI.ViewModels;

namespace LearnWebAPI.Views;

public partial class TodoDetailsPage : ContentPage
{
    public TodoDetailsPage(TodoDetailsPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
