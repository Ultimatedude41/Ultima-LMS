using System;
using System.Collections.Generic;
using System.Text;
using CLI.LMS.Model;
using Library.LMS.Services;

namespace Maui.LMS.ViewModels
{
	public class TeacherGradeSubmissionsViewViewModel
	{
		private int courseId;
		private int assignmentId;

		public TeacherGradeSubmissionsViewViewModel(int courseId, int assignmentId)
		{
			this.courseId = courseId;
			this.assignmentId = assignmentId;
		}

		public Course CurrentCourse
		{
			get
			{
				return CourseServiceProxy.Current.Courses.FirstOrDefault(c => c.Id == courseId);
			}
		}

		public Assignment CurrentAssignment
		{
			get
			{
				return CurrentCourse?.Assignments.FirstOrDefault(a => a.Id == assignmentId);
			}
		}

		public List<Submission> Submissions
		{
			get
			{
				// Only students still enrolled: an unenrolled student's work is kept, just not shown here
				var enrolledIds = CurrentCourse?.Students.Select(s => s.Id).ToHashSet() ?? new HashSet<int>();
				return CurrentAssignment?.Submissions.Where(s => enrolledIds.Contains(s.StudentId)).ToList() ?? new List<Submission>();
			}
		}

		public Student GetStudent(int studentId)
		{
			return StudentServiceProxy.Current.Students.FirstOrDefault(s => s.Id == studentId);
		}

		public void Save()
		{
			CourseServiceProxy.Current.AddOrUpdate(CurrentCourse);
		}
	}
}