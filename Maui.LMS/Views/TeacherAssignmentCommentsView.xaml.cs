using Library.LMS.Services;
using Maui.LMS.ViewModels;

namespace Maui.LMS.Views;

[QueryProperty(nameof(CourseId), "courseId")]
[QueryProperty(nameof(AssignmentId), "assignmentId")]
public partial class TeacherAssignmentCommentsView : ContentPage
{
	private TeacherAssignmentCommentsViewViewModel viewModel;
	private readonly List<int> commentStudentIds = new List<int>();
	private bool updatingPicker;

	public int CourseId { get; set; }
	public int AssignmentId { get; set; }

	public TeacherAssignmentCommentsView()
	{
		InitializeComponent();
	}

	protected override void OnNavigatedTo(NavigatedToEventArgs args)
	{
		base.OnNavigatedTo(args);

		viewModel = new TeacherAssignmentCommentsViewViewModel(CourseId, AssignmentId);

		AssignmentNameLabel.Text = viewModel.CurrentAssignment != null
			? $"Comments: {viewModel.CurrentAssignment.Name}"
			: "Comments";

		ReplyEditor.Text = string.Empty;
		LoadCommentPicker(null);
	}

	// Fills the student picker (with how many messages each student has) and shows the selected thread
	private void LoadCommentPicker(int? keepStudentId)
	{
		updatingPicker = true;

		commentStudentIds.Clear();
		var names = new List<string>();
		foreach (var student in viewModel.EnrolledStudents)
		{
			var name = student.Name ?? "Unknown";
			var count = viewModel.GetComments(student.Id).Count;
			commentStudentIds.Add(student.Id);
			names.Add(count == 0 ? name : $"{name} - {(count == 1 ? "1 comment" : $"{count} comments")}");
		}

		CommentStudentPicker.ItemsSource = names;
		CommentStudentPicker.SelectedIndex = keepStudentId.HasValue ? commentStudentIds.IndexOf(keepStudentId.Value) : -1;

		updatingPicker = false;
		ShowThread();
	}

	private int? SelectedCommentStudentId()
	{
		var index = CommentStudentPicker.SelectedIndex;
		return index >= 0 && index < commentStudentIds.Count ? commentStudentIds[index] : (int?)null;
	}

	private void ShowThread()
	{
		CommentsContainer.Clear();

		var studentId = SelectedCommentStudentId();
		ReplyEditor.IsVisible = studentId.HasValue;
		SendReplyButton.IsVisible = studentId.HasValue;

		if (!studentId.HasValue)
		{
			CommentsContainer.Add(new Label { Text = "No student selected.", TextColor = Colors.Gray });
			return;
		}

		var comments = viewModel.GetComments(studentId.Value);
		if (comments.Count == 0)
		{
			CommentsContainer.Add(new Label { Text = "No comments yet.", TextColor = Colors.Gray });
			return;
		}

		foreach (var comment in comments)
		{
			bool fromInstructor = comment.AuthorRole == "Instructor";

			CommentsContainer.Add(new Label
			{
				Text = $"{(fromInstructor ? "You (Instructor)" : StudentDisplayName(comment))} - {comment.Date}",
				FontSize = 12,
				FontAttributes = FontAttributes.Bold,
				TextColor = fromInstructor ? Colors.SteelBlue : Colors.Gray,
				Margin = new Thickness(0, 8, 0, 0)
			});
			CommentsContainer.Add(new Label { Text = comment.Text });
		}
	}

	// A comment keeps the name the student had when it was written, so show their current name when we can find them
	private static string StudentDisplayName(CLI.LMS.Model.AssignmentComment comment)
	{
		var student = StudentServiceProxy.Current.Students.FirstOrDefault(s => s.Id == comment.AuthorId);
		return student?.Name ?? comment.AuthorName;
	}

	private void OnCommentStudentChanged(object sender, EventArgs e)
	{
		if (updatingPicker) return;

		ReplyEditor.Text = string.Empty;
		ShowThread();
	}

	private void OnSendReplyClicked(object sender, EventArgs e)
	{
		var studentId = SelectedCommentStudentId();
		if (!studentId.HasValue) return;

		viewModel.AddInstructorComment(studentId.Value, ReplyEditor.Text);
		ReplyEditor.Text = string.Empty;
		LoadCommentPicker(studentId);
	}

	private void GoBackClicked(object sender, EventArgs e)
	{
		Shell.Current.GoToAsync($"//TeacherManageAssignments?courseId={CourseId}");
	}
}