using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace invigen.api.Models;

[Table("Invoices")]
public class Invoice
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public string ClientName { get; set; }

    public string ClientAddress { get; set; }

    public decimal TotalAmount { get; set;}
}
