
using Supabase;
using Services;
using Models;
namespace Repositories;

public class AuthenticationRepository
{
    
    private readonly AccountRepository _accountRepository;
    public AuthenticationRepository()
    {
      _accountRepository = new AccountRepository();
    }
    public async Task<AccountModel?> SignUpAsync(string username, string password)
    {
        //validations
        username = username.Trim();
        var existingAccount = await _accountRepository.GetAccountByUsernameAsync(username);

        if (existingAccount != null)
        {
            throw new Exception("Username already exists.");
        }
        var account = new AccountModel
        {
            Username = username,
            Password = password,
            CreatedAt = DateTime.UtcNow
        };

        //save
       return await _accountRepository.AddAccountAsync(account);

    }

    public async Task<AccountModel> LoginAsync(string username, string password)
    {
        username = username.Trim();

        var account = await _accountRepository.GetAccountByUsernameAsync(username);

        if(account == null || account.Password != password)
        {
            return null;
        }

        return account;
    
    }

}