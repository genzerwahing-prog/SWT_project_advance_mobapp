
using Models;
using Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ViewModels;

public partial class AuthenticationViewModel : ObservableObject
{
    private readonly AuthenticationService _authenticationService;

    // FORM DATA
    [ObservableProperty]
    private string username = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    // UI STATE
    [ObservableProperty]
    private string errorMessage = string.Empty;

    [ObservableProperty]
    private string successMessage = string.Empty;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private AccountModel? currentAccount;


    // CONSTRUCTOR
    public AuthenticationViewModel()
    {
        _authenticationService = new AuthenticationService();
    }


    // SIGN UP
    [RelayCommand]
    private async Task SignUpAsync()
    {
        if (IsBusy)
            return;

        ErrorMessage = string.Empty;
        SuccessMessage = string.Empty;

        try
        {
            IsBusy = true;

            var account = await _authenticationService.SignUpAsync(
                Username,
                Password
            );

            if (account == null)
            {
                ErrorMessage = "Sign up failed.";
                return;
            }

            SuccessMessage = "Sign up successful!";

            Password = string.Empty;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }


    // LOGIN
    [RelayCommand]
    private async Task LoginAsync()
    {
        if (IsBusy)
            return;

        ErrorMessage = string.Empty;
        SuccessMessage = string.Empty;

        try
        {
            IsBusy = true;

            var account = await _authenticationService.LoginAsync(
                Username,
                Password
            );

            if (account == null)
            {
                ErrorMessage = "Invalid username or password.";
                return;
            }

            CurrentAccount = account;

            SuccessMessage = $"Login successful! Welcome, {account.Username}.";

            Password = string.Empty;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }


    // LOGOUT
    [RelayCommand]
    private Task LogoutAsync()
    {
        CurrentAccount = null;

        Username = string.Empty;
        Password = string.Empty;

        ErrorMessage = string.Empty;
        SuccessMessage = "Logout successful!";

        return Task.CompletedTask;
    }
}
