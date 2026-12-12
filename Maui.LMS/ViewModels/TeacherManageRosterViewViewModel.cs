using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using CLI.LMS.Model;
using Library.LMS.Services;

namespace Maui.LMS.ViewModels
{
public class TeacherManageRosterViewViewModel : INotifyPropertyChanged
	{
		public int CourseId { get; }
		private string searchTerm = string.Empty;
		public string SearchTerm
		{
			get => searchTerm;
			set
			{
				if (searchTerm != (value ?? string.Empty))
				{
					searchTerm = value ?? string.Empty;
					OnPropertyChanged(nameof(SearchTerm));
					OnPropertyChanged(nameof(EnrolledStudents));
					OnPropertyChanged(nameof(AvailableStudents));
				}
			}
		}

		public TeacherManageRosterViewViewModel(int courseId)
		{
			CourseId = courseId;
		}

		public Course CurrentCourse
		{
			get
			{
				return CourseServiceProxy.Current.Courses.FirstOrDefault(c => c.Id == CourseId);
			}
		}

		public List<Student> EnrolledStudents
		{
			get
			{
				var list = CurrentCourse?.Students ?? new List<Student>();
				if (string.IsNullOrWhiteSpace(SearchTerm)) return list;
				var q = SearchTerm.Trim().ToLowerInvariant();
				return list.Where(s => ((s.Name ?? string.Empty).ToLowerInvariant().Contains(q) || (s.Code ?? string.Empty).ToLowerInvariant().Contains(q))).ToList();
			}
		}

		public List<Student> AvailableStudents
		{
			get
			{
				if (CurrentCourse == null)
					return StudentServiceProxy.Current.Students;

				// Compare by Id rather than object reference to avoid duplication when instances differ
				var list = StudentServiceProxy.Current.Students
					.Where(s => !CurrentCourse.Students.Any(cs => cs.Id == s.Id))
					.ToList();
				if (string.IsNullOrWhiteSpace(SearchTerm)) return list;
				var q = SearchTerm.Trim().ToLowerInvariant();
				return list.Where(s => ((s.Name ?? string.Empty).ToLowerInvariant().Contains(q) || (s.Code ?? string.Empty).ToLowerInvariant().Contains(q))).ToList();
			}
		}

		public void AddStudent(object student)
		{
			var studentToAdd = student as Student;
			if (studentToAdd != null && CurrentCourse != null)
			{
				// Ensure we have the server-canonical Student instance first
				try
				{
					var saved = StudentServiceProxy.Current.AddOrUpdate(studentToAdd);
					var toUse = saved ?? studentToAdd;

					// avoid duplicate by Id
					if (!CurrentCourse.Students.Any(cs => cs.Id == toUse.Id))
					{
						CurrentCourse.Students.Add(toUse);
					}

					// Persist roster change to server
					try
					{
						CourseServiceProxy.Current.AddOrUpdate(CurrentCourse);
					}
					catch
					{
						// ignore failures - UI will still show local change
					}
				}
				catch
				{
					// If student save fails, fall back to local add (avoid duplicate references)
					if (!CurrentCourse.Students.Any(cs => cs.Id == studentToAdd.Id))
					{
						CurrentCourse.Students.Add(studentToAdd);
					}
				}
			}
		}

		public void RemoveStudent(object student)
		{
			var studentToRemove = student as Student;
			if (studentToRemove != null && CurrentCourse != null)
			{
				CurrentCourse.Students.Remove(studentToRemove);
				// Persist roster change to server
				try
				{
					CourseServiceProxy.Current.AddOrUpdate(CurrentCourse);
				}
				catch
				{
					// ignore failures
				}
				OnPropertyChanged(nameof(EnrolledStudents));
				OnPropertyChanged(nameof(AvailableStudents));
			}
		}

		public event PropertyChangedEventHandler? PropertyChanged;

		protected void OnPropertyChanged(string propertyName)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}