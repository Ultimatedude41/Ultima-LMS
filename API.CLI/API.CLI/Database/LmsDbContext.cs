using CLI.LMS.Model;
using Microsoft.EntityFrameworkCore;

namespace API.CLI.Database
{
	// One row per course. The whole course is kept as JSON (a CourseDTO), because a course holds quizzes,
	// module content and links between assignments that don't map cleanly onto tables. Name, Code, Semester
	// and Section are also copied into their own columns, so the table is readable in any SQLite viewer.
	public class CourseRecord
	{
		public int Id { get; set; }
		public string? Name { get; set; }
		public string? Code { get; set; }
		public string? Semester { get; set; }
		public string? Section { get; set; }
		public string Json { get; set; } = string.Empty;
	}

	public class LmsDbContext : DbContext
	{
		public DbSet<Student> Students => Set<Student>();
		public DbSet<CourseRecord> Courses => Set<CourseRecord>();

		// The database is the file lms.db, in the folder the API runs from
		public static string DbPath
		{
			get { return Path.Combine(Directory.GetCurrentDirectory(), "lms.db"); }
		}

		protected override void OnConfiguring(DbContextOptionsBuilder options)
		{
			options.UseSqlite($"Data Source={DbPath}");
		}

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<Student>(e =>
			{
				e.ToTable("Students");
				e.HasKey(s => s.Id);
				e.Property(s => s.Id).ValueGeneratedNever();   // the app hands out the Ids
				e.Property(s => s.Name).IsRequired(false);
				e.Property(s => s.Code).IsRequired(false);
				e.Property(s => s.Classification).IsRequired(false);
			});

			modelBuilder.Entity<CourseRecord>(e =>
			{
				e.ToTable("Courses");
				e.HasKey(c => c.Id);
				e.Property(c => c.Id).ValueGeneratedNever();
			});
		}
	}
}
