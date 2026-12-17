using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CLI.LMS.Model;
using Library.LMS.Services;

namespace Maui.LMS.ViewModels
{
	public class TeacherAssignmentCommentsViewViewModel
	{
		private int courseId;
		private int assignmentId;

		public TeacherAssignmentCommentsViewViewModel(int courseId, int assignmentId)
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

		// Students still enrolled in the course (only they can have a conversation here)
		public List<Student> EnrolledStudents
		{
			get
			{
				return CurrentCourse?.Students.OrderBy(s => s.Name).ToList() ?? new List<Student>();
			}
		}

		// One student's private conversation with the instructor on this assignment
		public List<AssignmentComment> GetComments(int studentId)
		{
			return CurrentAssignment?.Comments?.Where(c => c.StudentId == studentId).OrderBy(c => c.Id).ToList()
				?? new List<AssignmentComment>();
		}

		public void AddInstructorComment(int studentId, string text)
		{
			if (string.IsNullOrWhiteSpace(text) || CurrentAssignment == null)
				return;

			CurrentAssignment.AddComment(studentId, "Instructor", 0, "Instructor", text.Trim());
			CourseServiceProxy.Current.AddOrUpdate(CurrentCourse);
		}
	}
}