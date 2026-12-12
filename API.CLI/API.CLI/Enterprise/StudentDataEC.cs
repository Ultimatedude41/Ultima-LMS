using System.Linq;
using API.CLI.Database;
using CLI.LMS.Model;

namespace API.CLI.Enterprise
{
	public class StudentDataEC
	{
		public StudentDataEC() { }

		public IEnumerable<Student> Students => FakeDatabase.Current.StudentDatas;

		public Student? Delete(int id)
		{
			var student = FakeDatabase.Current.StudentDatas.FirstOrDefault(s => s.Id == id);
			if (student != null)
			{
				// Remove from student list
				FakeDatabase.Current.StudentDatas.Remove(student);
				// Also remove student from any course rosters to avoid ghost references
				foreach (var course in FakeDatabase.Current.CourseDatas)
				{
					if (course?.Students != null && course.Students.Any())
					{
						course.Students.RemoveAll(s => s.Id == id);
					}
				}
			}
			return student;
		}

		public Student? AddOrUpdate(Student student)
		{
			var existing = FakeDatabase.Current.StudentDatas.FirstOrDefault(s => s.Id == student.Id);
			if (existing != null)
			{
				var index = FakeDatabase.Current.StudentDatas.IndexOf(existing);
				FakeDatabase.Current.StudentDatas.RemoveAt(index);
				// insert the updated student instance (canonical)
				FakeDatabase.Current.StudentDatas.Insert(index, student);
			}
			else
			{
				student.Id = NextKey;
				FakeDatabase.Current.StudentDatas.Add(student);
			}

			// Ensure all courses reference the server-canonical student instance so changes persist
			try
			{
				var canonical = FakeDatabase.Current.StudentDatas.FirstOrDefault(s => s.Id == student.Id);
				if (canonical != null)
				{
					foreach (var course in FakeDatabase.Current.CourseDatas)
					{
						if (course?.Students == null) continue;
						for (int i = 0; i < course.Students.Count; i++)
						{
							if (course.Students[i].Id == canonical.Id)
							{
								// replace reference so the course holds the canonical, persisted student
								course.Students[i] = canonical;
							}
						}
					}
				}
			}
			catch
			{
				// ignore any failures syncing course references to keep student save stable
			}

			return student;
		}

		public int NextKey
		{
			get
			{
				if (Students.Any())
				{
					return Students.Select(s => s.Id).Max() + 1;
				}
				return 1;
			}
		}
	}
}
