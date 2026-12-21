using System;
using System.Collections.Generic;
using System.Linq;
using CLI.LMS.Model;
using Library.LMS.Services;

namespace Maui.LMS.ViewModels
{
	public class TeacherStudentManagementViewViewModel
	{
		public List<Student> Students
		{
			get
			{
				return StudentServiceProxy.Current.Students ?? new List<Student>();
			}
		}

		public int GetStudentId(object student)
		{
			return (student as Student)?.Id ?? 0;
		}

		public void DeleteStudent(object student)
		{
			var studentToDelete = student as Student;
			if (studentToDelete != null)
			{
				// Remove the student, and all of their submissions and conversation comments, from every course, then save each
				// course that changed. (Matched by Id: courses loaded from the API hold their own copies.)
				// ToList: saving replaces the cached course, so don't loop over the live list.
				foreach (var course in CourseServiceProxy.Current.Courses.ToList())
				{
					bool changed = course.Students.RemoveAll(s => s.Id == studentToDelete.Id) > 0;

					foreach (var assignment in course.Assignments)
					{
						if (assignment.Submissions.RemoveAll(s => s.StudentId == studentToDelete.Id) > 0)
						{
							changed = true;
						}

						if (assignment.Comments != null && assignment.Comments.RemoveAll(c => c.StudentId == studentToDelete.Id) > 0)
						{
							changed = true;
						}
					}

					if (changed)
					{
						CourseServiceProxy.Current.AddOrUpdate(course);
					}
				}

				SubmitServiceProxy.Current.Submissions.RemoveAll(s => s.StudentId == studentToDelete.Id);

				// Delete through service proxy which calls API
				StudentServiceProxy.Current.Delete(studentToDelete);
			}
		}
	}
}