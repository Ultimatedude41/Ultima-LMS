using System;
using System.Collections.Generic;
using System.Text;
using CLI.LMS.Model;
using Library.LMS.Services;

namespace Maui.LMS.ViewModels
{
	public class TeacherAddContentViewViewModel
	{
		private int courseId;

		public TeacherAddContentViewViewModel(int courseId)
		{
			this.courseId = courseId;
		}

		public Course CurrentCourse
		{
			get
			{
				return CourseServiceProxy.Current.Courses.FirstOrDefault(c => c.Id == courseId);
			}
		}

		public int NextContentKey
		{
			get
			{
				// content Ids only need to be unique inside their course
				return (CurrentCourse?.Modules.SelectMany(m => m.Content).Select(c => c.Id).DefaultIfEmpty(0).Max() ?? 0) + 1;
			}
		}

		public List<Assignment> Assignments
		{
			get
			{
				return CurrentCourse?.Assignments ?? new List<Assignment>();
			}
		}
	}
}