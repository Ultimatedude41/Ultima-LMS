using CLI.LMS.Model;

namespace API.CLI.Database
{
	public class FakeDatabase
	{

		private List<Student> studentDatas;
		private List<Course> courseDatas;

		private FakeDatabase()
		{
			// Data saved on an earlier run is loaded instead of the sample data
			if (DatabaseStore.Current.Initialize())
			{
				studentDatas = DatabaseStore.Current.LoadStudents();
				courseDatas = DatabaseStore.Current.LoadCourses(studentDatas);
				return;
			}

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

			// ---- Sample data (the same sample set the client uses when it can't reach the API) ----

			// Assignments and quizzes. Ids are unique across every course.
			var a1 = new Assignment { Id = 1, Name = "Syntax Mastery", Description = "The Grade Calculator", AvailablePoints = 100, DueDate = "2026-02-15" };
			var a2 = new Assignment { Id = 2, Name = "Periodic Table Lab", Description = "Identify elements and their properties", AvailablePoints = 50, DueDate = "2026-02-22" };
			var a3 = new Assignment { Id = 3, Name = "GE L1-1 (XはYです)", Description = "I am.../It is...", AvailablePoints = 25, DueDate = "2025-08-18" };
			var a4 = new Assignment { Id = 4, Name = "Hello World Program", Description = "Write your first program", AvailablePoints = 50, DueDate = "2026-03-15" };
			var a5 = new Assignment { Id = 5, Name = "Periodic Trends Lab Report", Description = "Test and analyze elemental reactivity patterns", AvailablePoints = 75, DueDate = "2026-03-15" };
			var a6 = new Assignment { Id = 6, Name = "LC-L1 (New Friends)", Description = "Listen as Mary introduces herself in Japanese", AvailablePoints = 50, DueDate = "2025-10-15" };
			var a7 = new Quiz { Id = 7, Name = "C# Basics Quiz", Question = "What is the difference between a class and a struct in C#?", AvailablePoints = 100, DueDate = "2026-02-20" };
			var a8 = new Quiz { Id = 8, Name = "Elements Quiz", Question = "What is the atomic number of Carbon?", AvailablePoints = 100, DueDate = "2026-02-28" };
			var a9 = new Quiz { Id = 9, Name = "Writing Quiz L1", Question = "In Japanese, write an introduction about yourself.", AvailablePoints = 100, DueDate = "2025-09-01" };

			// Assignment groups (the weight is the percentage as entered, so each course adds up to 100)
			var g1 = new AGroup { Id = 1, Name = "Core Projects", Weight = 30, Assignments = new List<Assignment> { a1 } };
			var g2 = new AGroup { Id = 2, Name = "Labs", Weight = 20, Assignments = new List<Assignment> { a2 } };
			var g3 = new AGroup { Id = 3, Name = "Grammar Exercises", Weight = 20, Assignments = new List<Assignment> { a3 } };
			var g4 = new AGroup { Id = 4, Name = "Mini Codes", Weight = 20, Assignments = new List<Assignment> { a4 } };
			var g5 = new AGroup { Id = 5, Name = "Reports", Weight = 40, Assignments = new List<Assignment> { a5 } };
			var g6 = new AGroup { Id = 6, Name = "Listening Comprehension", Weight = 30, Assignments = new List<Assignment> { a6 } };
			var g7 = new AGroup { Id = 7, Name = "C# Quizzes", Weight = 50, Assignments = new List<Assignment> { a7 } };
			var g8 = new AGroup { Id = 8, Name = "Chem. Quizzes", Weight = 40, Assignments = new List<Assignment> { a8 } };
			var g9 = new AGroup { Id = 9, Name = "Japanese Quizzes", Weight = 50, Assignments = new List<Assignment> { a9 } };

			var alice = studentDatas[0];
			var bob = studentDatas[1];
			var charlie = studentDatas[2];
			var diana = studentDatas[3];

			// Course 1: Introduction to Programming
			var cs101 = courseDatas[0];
			cs101.SemesterStart = new DateTime(2026, 1, 12);
			cs101.SemesterEnd = new DateTime(2026, 5, 1);
			cs101.Students.AddRange(new[] { alice, bob });
			cs101.Assignments.AddRange(new Assignment[] { a1, a4, a7 });
			cs101.AGroups.AddRange(new[] { g1, g4, g7 });
			cs101.Modules.Add(new Module
			{
				Id = 1,
				Content = new List<ContentPlus>
				{
					new global::CLI.LMS.Model.Page { Id = 1, Name = "Introduction", Content = "What is programming?" },
					new global::CLI.LMS.Model.Page { Id = 2, Name = "Setup Guide", Content = "Setting up your IDE" }
				}
			});

			// Course 2: Chemistry I
			var chem101 = courseDatas[1];
			chem101.SemesterStart = new DateTime(2026, 1, 12);
			chem101.SemesterEnd = new DateTime(2026, 5, 1);
			chem101.Students.AddRange(new[] { bob, charlie });
			chem101.Assignments.AddRange(new Assignment[] { a2, a5, a8 });
			chem101.AGroups.AddRange(new[] { g2, g5, g8 });
			chem101.Modules.Add(new Module
			{
				Id = 1,
				Content = new List<ContentPlus>
				{
					new global::CLI.LMS.Model.Page { Id = 1, Name = "Chemistry Basics", Content = "What is chemistry?" },
					new global::CLI.LMS.Model.Page { Id = 2, Name = "Periodic Table", Content = "Understanding the periodic table" }
				}
			});

			// Course 3: Elementary Japanese I
			var jpn112 = courseDatas[2];
			jpn112.SemesterStart = new DateTime(2025, 8, 25);
			jpn112.SemesterEnd = new DateTime(2025, 12, 12);
			jpn112.Students.AddRange(new[] { alice, diana });
			jpn112.Assignments.AddRange(new Assignment[] { a3, a6, a9 });
			jpn112.AGroups.AddRange(new[] { g3, g6, g9 });
			jpn112.Modules.Add(new Module
			{
				Id = 1,
				Content = new List<ContentPlus>
				{
					new global::CLI.LMS.Model.Page { Id = 1, Name = "Writing Systems", Content = "Hiragana, Katakana, and basic stroke order" },
					new global::CLI.LMS.Model.Page { Id = 2, Name = "Daily Essentials", Content = "Self-introductions, greetings, and numbers 1-100" }
				}
			});

			// First run: save the sample data, so the next start loads it from the database
			DatabaseStore.Current.SaveAll(studentDatas, courseDatas);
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