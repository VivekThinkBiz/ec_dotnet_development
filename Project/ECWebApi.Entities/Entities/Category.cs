using System;
using System.Collections.Generic;

namespace ECWebApi.Entities.Entities;

public partial class Category
{
    public long Id { get; set; }

    public string? Name { get; set; }

    public string? Slug { get; set; }

    public int? ParentId { get; set; }

    public int? Position { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public string Code { get; set; } = null!;

    public bool IsActive { get; set; }

    public virtual ICollection<ProductCategory> ProductCategories { get; set; } = new List<ProductCategory>();
}
