using System;
using System.Collections.Generic;

namespace ECWebApi.Entities.Entities;

public partial class Order
{
    public long Id { get; set; }

    public long CustomerId { get; set; }

    public string? Status { get; set; }

    public int? TotalCents { get; set; }

    public string? Currency { get; set; }

    public DateTime? OrderedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public virtual ICollection<Shipment> Shipments { get; set; } = new List<Shipment>();
}
