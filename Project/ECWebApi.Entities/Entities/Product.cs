using System;
using System.Collections.Generic;

namespace ECWebApi.Entities.Entities;

public partial class Product
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public string Slug { get; set; } = null!;

    public string? Description { get; set; }

    public int Price { get; set; }

    public string Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public string? ProductCode { get; set; }

    public string? MakerName { get; set; }

    public string? Size { get; set; }

    public string? LongDescription { get; set; }

    public decimal? PriceWithoutTax { get; set; }

    public decimal? PriceWithTax { get; set; }

    public decimal? TaxPercentage { get; set; }

    public bool IsLimitedQuantity { get; set; }

    public int? AvailableStock { get; set; }

    public DateOnly? AcceptanceDeadlineDate { get; set; }

    public bool DeliveryDateRequired { get; set; }

    public bool IsOutOfStock { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual ICollection<ProductCategory> ProductCategories { get; set; } = new List<ProductCategory>();

    public virtual ICollection<ProductImage> ProductImages { get; set; } = new List<ProductImage>();
}
