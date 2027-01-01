using Microsoft.EntityFrameworkCore;

namespace SlothSec.WebAPI.Data;

public class SlothSecDbContext : DbContext
{
    public SlothSecDbContext(DbContextOptions<SlothSecDbContext> options) : base(options) { }

    public DbSet<SavedAssessment> Assessments => Set<SavedAssessment>();
}
