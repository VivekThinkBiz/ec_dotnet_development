using System;
using System.Collections.Generic;

namespace ECWebApi.Entities.Entities;

public partial class Payment
{
    public long Id { get; set; }

    public long OrderId { get; set; }

    public int? AmountCents { get; set; }

    public string? Currency { get; set; }

    public string? Status { get; set; }

    public string? PaymentMethod { get; set; }

    public string? TransactionId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Order Order { get; set; } = null!;
}
