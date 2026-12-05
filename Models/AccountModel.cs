namespace Models;

using System.ComponentModel.DataAnnotations;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

[Table("accounts")]
public partial class AccountModel : BaseModel
{
    [PrimaryKey("id")]
    public int Id { get; set; }

    [Column("username"), Required]
    public string Username { get; set; }  = string.Empty;  
    [Column("password"), Required]
    public string Password { get; set; } = string.Empty;  

    [Column("email"), EmailAddress, Required] 
    public string? Email { get; set; } = string.Empty;  
}