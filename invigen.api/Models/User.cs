using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace invigen.api.Models;

[Table("Users")]
public class User
{
    public Guid Id { get; set; }

    public string FirstName { get; set; }

    public string LastName { get; set; }

    public string ShopName { get; set; }

    public string Address { get; set; }

    public string PasswordHash { get; set; }

}
