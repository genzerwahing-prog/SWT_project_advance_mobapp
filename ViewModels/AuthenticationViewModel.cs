namespace ViewModels;

using Models;
using Repositories;
using Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
public partial class AuthenticationViewModel : ObservableObject
{
    private AuthenticationRepository _authenticationRepository;

    [ObservableProperty]
    private string username = string.Empty;

    [ObservableProperty]
    private string email = string.Empty ;

    [ObservableProperty]
    private string password = string.Empty;

    public AuthenticationViewModel()
    {
        _authenticationRepository = new AuthenticationRepository();
    }

    [RelayCommand]
    public async Task SignUpAsync()
    {
        var account = new AccountModel
        {
            Username = this.Username,
            Password = this.Password,
            Email = this.Email
        };

      //  await _authenticationRepository.AddAccountAsync(account);

    }
   
}