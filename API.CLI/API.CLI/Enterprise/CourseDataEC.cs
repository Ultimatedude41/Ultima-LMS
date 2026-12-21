using System;
using System.Collections.Generic;
using System.Linq;
using CLI.LMS.Model;
using API.CLI.Database;

namespace API.CLI.Enterprise
{
	public class CourseDataEC
	{
		public CourseDataEC() { }

		public IEnumerable<Course> Courses => FakeDatabase.Current.CourseDatas;

		public Course? Delete(int id)
		{
			var course = FakeDatabase.Current.CourseDatas.FirstOrDefault(c => c.Id == id);
			if (course != null)
			{
				FakeDatabase.Current.CourseDatas.Remove(course);
				DatabaseStore.Current.DeleteCourse(id);
			}
			return course;
		}

		public Course? AddOrUpdate(Course course)
		{
			bool addedStudents = false;

			// Ensure student references inside the course point to the server's student instances
			if (course.Students != null && course.Students.Any())
			{
				var mapped = new List<Student>();
				foreach (var s in course.Students)
				{
					var existingStudent = FakeDatabase.Current.StudentDatas.FirstOrDefault(st => st.Id == s.Id);
					if (existingStudent != null)
					{
						mapped.Add(existingStudent);
					}
					else
					{
						// If student not found on server, add it to server student list and use that instance
						if (s.Id == 0)
						{
							s.Id = FakeDatabase.Current.StudentDatas.Any() ? FakeDatabase.Current.StudentDatas.Select(st => st.Id).Max() + 1 : 1;
						}
						FakeDatabase.Current.StudentDatas.Add(s);
						addedStudents = true;
						mapped.Add(s);
					}
				}
				course.Students = mapped;
			}

			// Keep announcement Ids unique (the model's own counter restarts on every app launch)
			EnsureUniqueAnnouncementIds(course);

			var existing = FakeDatabase.Current.CourseDatas.FirstOrDefault(c => c.Id == course.Id);
			if (existing != null)
			{
				var index = FakeDatabase.Current.CourseDatas.IndexOf(existing);
				FakeDatabase.Current.CourseDatas.RemoveAt(index);
				FakeDatabase.Current.CourseDatas.Insert(index, course);
			}
			else
			{
				course.Id = NextKey;

				// A brand-new course starts with a welcome announcement (same one the seed courses get)
				if (!course.Announcements.Any())
				{
					course.Announcements.Add(new Announcement
					{
						Title = $"Welcome to {course.Name}!",
						Message = "Check this space regularly for important updates and announcements throughout the semester.",
						PostDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
					});
					// give it a unique Id
					EnsureUniqueAnnouncementIds(course);
				}

				FakeDatabase.Current.CourseDatas.Add(course);
			}

			// save the course, and any students the course brought in
			DatabaseStore.Current.SaveCourse(course);
			if (addedStudents)
			{
				DatabaseStore.Current.SaveStudents(FakeDatabase.Current.StudentDatas);
			}

			return course;
		}

		private static void EnsureUniqueAnnouncementIds(Course course)
		{
			if (course.Announcements == null)
			{
				course.Announcements = new List<Announcement>();
			}

			// Ids already used by announcements in other courses
			var used = FakeDatabase.Current.CourseDatas
				.Where(c => c.Id != course.Id)
				.SelectMany(c => c.Announcements)
				.Select(a => a.Id)
				.ToHashSet();

			var next = Math.Max(
				used.DefaultIfEmpty(0).Max(),
				course.Announcements.Select(a => a.Id).DefaultIfEmpty(0).Max());

			foreach (var announcement in course.Announcements)
			{
				if (announcement.Id <= 0 || !used.Add(announcement.Id))
				{
					next++;
					announcement.Id = next;
					used.Add(next);
				}
			}
		}

		public int NextKey
		{
			get
			{
				var courses = FakeDatabase.Current.CourseDatas;
				if (courses.Any())
				{
					return courses.Select(c => c.Id).Max() + 1;
				}
				return 1;
			}
		}
	}
}