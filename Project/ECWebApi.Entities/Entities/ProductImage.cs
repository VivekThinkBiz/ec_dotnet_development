using System;
using System.Collections.Generic;

namespace ECWebApi.Entities.Entities;

public partial class ProductImage
{
    public long Id { get; set; }

    public long ProductId { get; set; }

    public string ImageUrl { get; set; } = null!;

    public string ImageType { get; set; } = null!;

    public int? SortOrder { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public string? ContentType { get; set; }

    public string? OriginalFilename { get; set; }

    public virtual Product Product { get; set; } = null!;
}
