using System;
using System.Collections.Generic;

namespace ECWebApi.Entities.Entities;

public partial class Shipment
{
    public long Id { get; set; }

    public long OrderId { get; set; }

    public string? TrackingNumber { get; set; }

    public string? Carrier { get; set; }

    public string? Status { get; set; }

    public DateTime? ShippedAt { get; set; }

    public DateTime? DeliveredAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Order Order { get; set; } = null!;
}
