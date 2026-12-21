using System.Text.Json;
using CLI.LMS.Model;
using Microsoft.EntityFrameworkCore;
using Library.LMS.DTO;

namespace API.CLI.Database
{
	// Keeps the API's data between runs in a SQLite database (lms.db) through EF Core:
	//   Students   one row per student (Id, Name, Code, Classification)
	//   Courses    one row per course, with the whole course stored as JSON (a CourseDTO)
	// FakeDatabase loads this when the API starts (or saves its sample data the first time), and the
	// Enterprise classes save after every change.
	public class DatabaseStore
	{
		private static readonly object _lock = new object();
		private static DatabaseStore? _instance;

		public static DatabaseStore Current
		{
			get
			{
				lock (_lock)
				{
					if (_instance == null)
					{
						_instance = new DatabaseStore();
					}
					return _instance;
				}
			}
		}

		private DatabaseStore() { }

		// Opens the database, creating the file and its tables if they don't exist yet.
		// Returns true when the database already existed, meaning there is saved data to load.
		public bool Initialize()
		{
			lock (_lock)
			{
				using var db = new LmsDbContext();
				var created = db.Database.EnsureCreated();
				Console.WriteLine($"LMS database: {LmsDbContext.DbPath}");
				return !created;
			}
		}

		// ---------- LOAD ----------

		public List<Student> LoadStudents()
		{
			lock (_lock)
			{
				using var db = new LmsDbContext();
				return db.Students.AsNoTracking().OrderBy(s => s.Id).ToList();
			}
		}

		public List<Course> LoadCourses(List<Student> students)
		{
			lock (_lock)
			{
				var courses = new List<Course>();
				using var db = new LmsDbContext();

				foreach (var record in db.Courses.AsNoTracking().OrderBy(c => c.Id).ToList())
				{
					try
					{
						var dto = JsonSerializer.Deserialize<CourseDTO>(record.Json);
						if (dto != null)
						{
							var course = dto.ToModel();
							// the roster points at the same student objects the student list holds
							course.Students = course.Students
								.Select(s => students.FirstOrDefault(x => x.Id == s.Id) ?? s)
								.ToList();
							courses.Add(course);
						}
					}
					catch (Exception ex)
					{
						Console.WriteLine($"Database could not read course {record.Id}: {ex.Message}");
					}
				}
				return courses;
			}
		}

		// ---------- SAVE ----------

		public void SaveStudent(Student student)
		{
			SaveStudents(new[] { student });
		}

		public void SaveStudents(IEnumerable<Student> students)
		{
			lock (_lock)
			{
				try
				{
					using var db = new LmsDbContext();
					foreach (var student in students.ToList())
					{
						var existing = db.Students.Find(student.Id);
						if (existing == null)
						{
							db.Students.Add(student);
						}
						else
						{
							db.Entry(existing).CurrentValues.SetValues(student);
						}
					}
					db.SaveChanges();
				}
				catch (Exception ex)
				{
					Console.WriteLine($"Database could not save students: {ex.Message}");
				}
			}
		}

		public void DeleteStudent(int id)
		{
			lock (_lock)
			{
				try
				{
					using var db = new LmsDbContext();
					var existing = db.Students.Find(id);
					if (existing != null)
					{
						db.Students.Remove(existing);
						db.SaveChanges();
					}
				}
				catch (Exception ex)
				{
					Console.WriteLine($"Database could not delete student {id}: {ex.Message}");
				}
			}
		}

		public void SaveCourse(Course course)
		{
			SaveCourses(new[] { course });
		}

		public void SaveCourses(IEnumerable<Course> courses)
		{
			lock (_lock)
			{
				try
				{
					using var db = new LmsDbContext();
					foreach (var course in courses.ToList())
					{
						var record = db.Courses.Find(course.Id);
						if (record == null)
						{
							record = new CourseRecord { Id = course.Id };
							db.Courses.Add(record);
						}

						record.Name = course.Name;
						record.Code = course.Code;
						record.Semester = course.Semester;
						record.Section = course.Section;
						record.Json = JsonSerializer.Serialize(new CourseDTO(course));
					}
					db.SaveChanges();
				}
				catch (Exception ex)
				{
					Console.WriteLine($"Database could not save courses: {ex.Message}");
				}
			}
		}

		public void DeleteCourse(int id)
		{
			lock (_lock)
			{
				try
				{
					using var db = new LmsDbContext();
					var record = db.Courses.Find(id);
					if (record != null)
					{
						db.Courses.Remove(record);
						db.SaveChanges();
					}
				}
				catch (Exception ex)
				{
					Console.WriteLine($"Database could not delete course {id}: {ex.Message}");
				}
			}
		}

		// Used the first time, to save the sample data
		public void SaveAll(IEnumerable<Student> students, IEnumerable<Course> courses)
		{
			SaveStudents(students);
			SaveCourses(courses);
		}
	}
}