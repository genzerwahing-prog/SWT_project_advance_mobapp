
using Supabase;
using Services;
using Models;
namespace Repositories;
public class AccountRepository
{
    private readonly SupabaseClientProvider _supabaseClientProvider = SupabaseClientProvider.Instance;
    public AccountRepository()
    {
        
    }

    //CRUD functions
    public async Task AddAccountAsync(AccountModel account)
    {
        var newAccount = new AccountModel
        {
            Username = account.Username,
            Password = account.Password,
            Email = account.Email
        };    

        await _supabaseClientProvider.client.From<AccountModel>().Insert(newAccount);    
    }

    

}