using System;
using System.Collections.Generic;

namespace ECWebApi.Entities.Entities;

public partial class ProductCategory
{
    public long Id { get; set; }

    public long ProductId { get; set; }

    public long CategoryId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}
