using CLI.LMS.Model;
using Library.LMS.Services;

namespace Maui.LMS.Views;

[QueryProperty(nameof(CourseId), "courseId")]
public partial class TeacherCopyCourseView : ContentPage
{
	private Course originalCourse;

	public int CourseId { get; set; }

	public TeacherCopyCourseView()
	{
		InitializeComponent();
	}

	protected override void OnNavigatedTo(NavigatedToEventArgs args)
	{
		base.OnNavigatedTo(args);

		originalCourse = CourseServiceProxy.Current.Courses.FirstOrDefault(c => c.Id == CourseId);

		if (originalCourse != null)
		{
			OriginalCourseLabel.Text = $"Copying: {originalCourse}";
			SectionEntry.Text = string.Empty;
			SemesterEntry.Text = string.Empty;

			SemesterDatesSwitch.IsToggled = false;
			SemesterStartPicker.Date = DateTime.Today;
			SemesterEndPicker.Date = DateTime.Today.AddMonths(4);
			SemesterStartPicker.IsEnabled = false;
			SemesterEndPicker.IsEnabled = false;
			SemesterErrorLabel.IsVisible = false;
		}
	}

	private void OnSemesterDatesToggled(object sender, ToggledEventArgs e)
	{
		SemesterStartPicker.IsEnabled = e.Value;
		SemesterEndPicker.IsEnabled = e.Value;
	}

	private void OnCopyCourseClicked(object sender, EventArgs e)
	{
		if (string.IsNullOrWhiteSpace(SectionEntry.Text) ||
			string.IsNullOrWhiteSpace(SemesterEntry.Text))
		{
			return;
		}

		if (originalCourse == null) return;

		if (SemesterDatesSwitch.IsToggled && SemesterEndPicker.Date < SemesterStartPicker.Date)
		{
			SemesterErrorLabel.Text = "The stop date can't be before the start date.";
			SemesterErrorLabel.IsVisible = true;
			return;
		}
		SemesterErrorLabel.IsVisible = false;

		// Create new course with updated section and semester
		var newCourse = new Course
		{
			Code = originalCourse.Code,
			Name = originalCourse.Name,
			Section = SectionEntry.Text,
			Description = originalCourse.Description,
			Semester = SemesterEntry.Text,
			SemesterStart = SemesterDatesSwitch.IsToggled ? SemesterStartPicker.Date : null,
			SemesterEnd = SemesterDatesSwitch.IsToggled ? SemesterEndPicker.Date : null
		};

		// Copy assignments (without submissions), remembering which copy belongs to which original
		var copiedAssignments = new Dictionary<int, Assignment>();
		foreach (var assignment in originalCourse.Assignments)
		{
			// a quiz stays a quiz (and keeps its question)
			Assignment newAssignment = assignment is Quiz quiz
				? new Quiz { Question = quiz.Question }
				: new Assignment();

			newAssignment.Name = assignment.Name;
			newAssignment.Description = assignment.Description;
			newAssignment.AvailablePoints = assignment.AvailablePoints;
			newAssignment.DueDate = assignment.DueDate;

			AssignmentServiceProxy.Current.Add(newAssignment);
			newCourse.Assignments.Add(newAssignment);
			copiedAssignments[assignment.Id] = newAssignment;
		}

		// Copy modules and content (Ids only need to be unique inside the new course)
		var nextContentId = 1;
		foreach (var module in originalCourse.Modules)
		{
			var newModule = new Module { Id = newCourse.Modules.Count + 1 };

			// Copy content
			foreach (var content in module.Content)
			{
				ContentPlus newContent = null;

				if (content is CLI.LMS.Model.Page page)
				{
					newContent = new CLI.LMS.Model.Page
					{
						Name = page.Name,
						Content = page.Content
					};
				}
				else if (content is FilePlus file)
				{
					newContent = new FilePlus
					{
						Name = file.Name,
						FilePath = file.FilePath
					};
				}
				else if (content is AssignPlus assignPlus)
				{
					// Link to the copy of the same assignment (by Id, so same-named assignments can't get mixed up)
					Assignment copiedAssignment = null;
					if (assignPlus.Assignment != null)
					{
						copiedAssignments.TryGetValue(assignPlus.Assignment.Id, out copiedAssignment);
					}
					if (copiedAssignment != null)
					{
						newContent = new AssignPlus
						{
							Name = assignPlus.Name,
							Assignment = copiedAssignment
						};
					}
				}

				if (newContent != null)
				{
					newContent.Id = nextContentId++;
					newModule.Content.Add(newContent);
				}
			}

			newCourse.Modules.Add(newModule);
		}

		// Copy assignment groups
		foreach (var agroup in originalCourse.AGroups)
		{
			var newAGroup = new AGroup
			{
				Name = agroup.Name,
				Weight = agroup.Weight
			};

			AGroupServiceProxy.Current.Add(newAGroup);

			// Link copied assignments to the new group
			foreach (var assignment in agroup.Assignments)
			{
				// same copy the assignment got above (matched by Id, so same-named assignments can't get mixed up)
				copiedAssignments.TryGetValue(assignment.Id, out var copiedAssignment);
				if (copiedAssignment != null)
				{
					newAGroup.Assignments.Add(copiedAssignment);
				}
			}

			newCourse.AGroups.Add(newAGroup);
		}

		// Save the finished copy (course, assignments, modules and groups) in one go
		CourseServiceProxy.Current.AddOrUpdate(newCourse);

		// Navigate back
		Shell.Current.GoToAsync("//TeacherCourseManagement");
	}

	private void OnCancelClicked(object sender, EventArgs e)
	{
		Shell.Current.GoToAsync("//TeacherCourseManagement");
	}
}