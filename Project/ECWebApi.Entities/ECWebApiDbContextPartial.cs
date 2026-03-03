using Microsoft.EntityFrameworkCore;

namespace ECWebApi.Entities;

/// <summary>
/// Partial extension of the scaffolded DbContext for custom configuration.
/// Implements the generated partial hook so SonarAnalyzer S3251 is satisfied.
/// </summary>
public partial class ECWebApiDbContext
{
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        // Reserved for custom model builder extensions that should not be placed
        // in the scaffolded ECWebApiDbContext.cs file.
    }
}
