using System;
using System.Collections.Generic;

namespace ECWebApi.Entities.Entities;

public partial class SchemaMigration
{
    public string Version { get; set; } = null!;
}
