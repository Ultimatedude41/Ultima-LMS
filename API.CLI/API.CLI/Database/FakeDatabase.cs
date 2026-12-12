using CLI.LMS.Model;

namespace API.CLI.Database
{
	public class FakeDatabase
	{

		private List<Student> studentDatas;
		private List<Course> courseDatas;

		private FakeDatabase()
		{
			studentDatas = new List<Student>
		{
			new Student { Id = 1, Name = "Alice Johnson", Code = "S1001", Classification = "Freshman" },
			new Student { Id = 2, Name = "Bob Smith", Code = "S1002", Classification = "Sophomore" },
			new Student { Id = 3, Name = "Charlie Brown", Code = "S1003", Classification = "Junior" },
			new Student { Id = 4, Name = "Diana Prince", Code = "S1004", Classification = "Senior" } };

			courseDatas = new List<Course>
		{
			new Course { Id = 1, Name = "Introduction to Programming", Code = "CS101", Semester = "Spring 2026", Section = "A", Description = "Learn the basics of programming" },
			new Course { Id = 2, Name = "Chemistry I", Code = "CHEM101", Semester = "Spring 2026", Section = "B", Description = "Properties of atoms and physical states of matter" },
			new Course { Id = 3, Name = "Elementary Japanese I", Code = "JPN112", Semester = "Fall 2025", Section = "A", Description = "Fundamental Japanese grammar, vocabulary, and writing" } };

			// Welcome announcement for each course (Id matches the course Id: 1, 2, 3)
			foreach (var course in courseDatas)
			{
				course.Announcements.Add(new Announcement
				{
					Id = course.Id,
					Title = $"Welcome to {course.Name}!",
					Message = "Check this space regularly for important updates and announcements throughout the semester.",
					PostDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
				});
			}
		}

		private static FakeDatabase? instance;
		public static FakeDatabase Current
		{
			get
			{
				if (instance == null)
				{
					instance = new FakeDatabase();
				}
				return instance;
			}
		}

		public List<Student> StudentDatas => studentDatas;
		public List<Course> CourseDatas => courseDatas;
	}
}