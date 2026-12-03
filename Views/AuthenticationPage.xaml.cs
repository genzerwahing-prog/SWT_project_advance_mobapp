namespace SWT_project_advance_mobapp.Views;

public partial class AuthenticationPage : ContentPage
{
	public AuthenticationPage()
	{
		InitializeComponent();
		BindingContext = new ViewModels.AuthenticationViewModel();
	}
}