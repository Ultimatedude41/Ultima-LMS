using CLI.LMS.Model;
using Library.LMS.Services;

namespace Maui.LMS.Views;

[QueryProperty(nameof(CourseId), "courseId")]
[QueryProperty(nameof(GroupId), "groupId")]
public partial class TeacherEditAssignmentGroupView : ContentPage
{
	private Course currentCourse;
	private AGroup currentGroup;

	public int CourseId { get; set; }
	public int GroupId { get; set; }

	public TeacherEditAssignmentGroupView()
	{
		InitializeComponent();
	}

	protected override void OnNavigatedTo(NavigatedToEventArgs args)
	{
		base.OnNavigatedTo(args);

		currentCourse = CourseServiceProxy.Current.Courses.FirstOrDefault(c => c.Id == CourseId);
		currentGroup = currentCourse?.AGroups.FirstOrDefault(g => g.Id == GroupId);

		if (currentGroup != null)
		{
			NameEntry.Text = currentGroup.Name;
			WeightEntry.Text = currentGroup.Weight.ToString();
		}
	}

	private void OnSaveClicked(object sender, EventArgs e)
	{
		if (string.IsNullOrWhiteSpace(NameEntry.Text) ||
			string.IsNullOrWhiteSpace(WeightEntry.Text))
		{
			return;
		}

		if (!double.TryParse(WeightEntry.Text, out double weight))
		{
			return;
		}

		if (currentGroup != null)
		{
			currentGroup.Name = NameEntry.Text;
			currentGroup.Weight = weight;
			CourseServiceProxy.Current.AddOrUpdate(currentCourse);
		}

		Shell.Current.GoToAsync($"//TeacherManageAssignmentGroups?courseId={CourseId}");
	}

	private void OnCancelClicked(object sender, EventArgs e)
	{
		Shell.Current.GoToAsync($"//TeacherManageAssignmentGroups?courseId={CourseId}");
	}
}