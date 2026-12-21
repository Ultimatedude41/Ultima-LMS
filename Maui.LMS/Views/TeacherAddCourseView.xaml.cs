using CLI.LMS.Model;
using Library.LMS.Services;

namespace Maui.LMS.Views;

public partial class TeacherAddCourseView : ContentPage
{
	public TeacherAddCourseView()
	{
		InitializeComponent();
	}

	protected override void OnNavigatedTo(NavigatedToEventArgs args)
	{
		base.OnNavigatedTo(args);

		CodeEntry.Text = string.Empty;
		NameEntry.Text = string.Empty;
		SectionEntry.Text = string.Empty;
		DescriptionEditor.Text = string.Empty;
		SemesterEntry.Text = string.Empty;

		SemesterDatesSwitch.IsToggled = false;
		SemesterStartPicker.Date = DateTime.Today;
		SemesterEndPicker.Date = DateTime.Today.AddMonths(4);
		SemesterStartPicker.IsEnabled = false;
		SemesterEndPicker.IsEnabled = false;
		SemesterErrorLabel.IsVisible = false;
	}

	private void OnSemesterDatesToggled(object sender, ToggledEventArgs e)
	{
		SemesterStartPicker.IsEnabled = e.Value;
		SemesterEndPicker.IsEnabled = e.Value;
	}

	private void OnCreateCourseClicked(object sender, EventArgs e)
	{
		if (string.IsNullOrWhiteSpace(CodeEntry.Text) ||
			string.IsNullOrWhiteSpace(NameEntry.Text) ||
			string.IsNullOrWhiteSpace(SectionEntry.Text) ||
			string.IsNullOrWhiteSpace(DescriptionEditor.Text) ||
			string.IsNullOrWhiteSpace(SemesterEntry.Text))
		{
			return;
		}

		if (SemesterDatesSwitch.IsToggled && SemesterEndPicker.Date < SemesterStartPicker.Date)
		{
			SemesterErrorLabel.Text = "The stop date can't be before the start date.";
			SemesterErrorLabel.IsVisible = true;
			return;
		}
		SemesterErrorLabel.IsVisible = false;

		var newCourse = new Course
		{
			Code = CodeEntry.Text,
			Name = NameEntry.Text,
			Section = SectionEntry.Text,
			Description = DescriptionEditor.Text,
			Semester = SemesterEntry.Text,
			SemesterStart = SemesterDatesSwitch.IsToggled ? SemesterStartPicker.Date : null,
			SemesterEnd = SemesterDatesSwitch.IsToggled ? SemesterEndPicker.Date : null
		};

		CourseServiceProxy.Current.AddOrUpdate(newCourse);

		Shell.Current.GoToAsync("//TeacherCourseManagement");
	}

	private void OnCancelClicked(object sender, EventArgs e)
	{
		Shell.Current.GoToAsync("//TeacherCourseManagement");
	}
}