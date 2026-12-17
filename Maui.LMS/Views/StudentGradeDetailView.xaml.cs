using CLI.LMS.Model;
using Library.LMS.Services;

namespace Maui.LMS.Views;

[QueryProperty(nameof(StudentId), "studentId")]
[QueryProperty(nameof(CourseId), "courseId")]
[QueryProperty(nameof(AssignmentId), "assignmentId")]
public partial class StudentGradeDetailView : ContentPage
{
	private Submission currentSubmission;

	public int StudentId { get; set; }
	public int CourseId { get; set; }
	public int AssignmentId { get; set; }

	public StudentGradeDetailView()
	{
		InitializeComponent();
	}

	protected override void OnNavigatedTo(NavigatedToEventArgs args)
	{
		base.OnNavigatedTo(args);

		// Reset all fields
		FileSection.IsVisible = false;
		FilePathLabel.Text = string.Empty;
		FileContentLabel.Text = string.Empty;
		FileContentLabel.IsVisible = false;
		CommentEditor.Text = string.Empty;

		var assignment = CourseServiceProxy.Current.Courses.FirstOrDefault(c => c.Id == CourseId)?.Assignments.FirstOrDefault(a => a.Id == AssignmentId);
		currentSubmission = assignment?.Submissions.FirstOrDefault(s => s.StudentId == StudentId);

		if (assignment != null)
		{
			AssignmentNameLabel.Text = assignment.Name;

			if (currentSubmission != null)
			{
				if (currentSubmission.Grade.HasValue)
				{
					GradeLabel.Text = currentSubmission.NeedsRegrade
						? $"Previous grade: {currentSubmission.Grade}/{assignment.AvailablePoints} - resubmitted, waiting for your instructor to regrade"
						: $"Grade: {currentSubmission.Grade}/{assignment.AvailablePoints}";
				}
				else
				{
					GradeLabel.Text = "Not Graded Yet";
				}

				SubmissionDateLabel.Text = $"Submitted: {currentSubmission.SubmissionDate}";
				FeedbackLabel.Text = !string.IsNullOrWhiteSpace(currentSubmission.Comment)
					? $"Feedback: {currentSubmission.Comment}"
					: "No feedback provided";

				SubmissionContentLabel.Text = currentSubmission.Content ?? "No content";

				// Display file if exists
				if (!string.IsNullOrWhiteSpace(currentSubmission.FilePath))
				{
					FileSection.IsVisible = true;
					FilePathLabel.Text = currentSubmission.FilePath;

					if (IsTextFile(currentSubmission.FilePath))
					{
						try
						{
							FileContentLabel.Text = File.ReadAllText(currentSubmission.FilePath);
							FileContentLabel.IsVisible = true;
						}
						catch
						{
							FileContentLabel.IsVisible = false;
						}
					}
				}
			}
			else
			{
				GradeLabel.Text = "Not Submitted";
				SubmissionDateLabel.Text = "";
				FeedbackLabel.Text = "";
				SubmissionContentLabel.Text = "";
			}
		}

		LoadComments(assignment);
	}

	private void LoadComments(Assignment assignment)
	{
		CommentsContainer.Clear();

		var comments = assignment?.Comments?.Where(c => c.StudentId == StudentId).OrderBy(c => c.Id).ToList();
		if (comments == null || comments.Count == 0)
		{
			CommentsContainer.Add(new Label { Text = "No comments yet.", TextColor = Colors.Gray, HorizontalOptions = LayoutOptions.Center });
			return;
		}

		foreach (var comment in comments)
		{
			bool fromInstructor = comment.AuthorRole == "Instructor";

			CommentsContainer.Add(new Label
			{
				Text = $"{(fromInstructor ? "Instructor" : "You")} - {comment.Date}",
				FontSize = 12,
				FontAttributes = FontAttributes.Bold,
				TextColor = fromInstructor ? Colors.SteelBlue : Colors.Gray,
				HorizontalOptions = LayoutOptions.Center,
				Margin = new Thickness(0, 8, 0, 0)
			});
			CommentsContainer.Add(new Label { Text = comment.Text, HorizontalOptions = LayoutOptions.Center });
		}
	}

	private void OnSendCommentClicked(object sender, EventArgs e)
	{
		if (string.IsNullOrWhiteSpace(CommentEditor.Text)) return;

		var course = CourseServiceProxy.Current.Courses.FirstOrDefault(c => c.Id == CourseId);
		var assignment = course?.Assignments.FirstOrDefault(a => a.Id == AssignmentId);
		var student = StudentServiceProxy.Current.Students.FirstOrDefault(s => s.Id == StudentId);
		if (course == null || assignment == null || student == null) return;

		assignment.AddComment(StudentId, "Student", StudentId, student.Name, CommentEditor.Text.Trim());
		CourseServiceProxy.Current.AddOrUpdate(course);

		CommentEditor.Text = string.Empty;

		// saving replaces the cached course with the server's copy, so look the assignment up again
		LoadComments(CourseServiceProxy.Current.Courses.FirstOrDefault(c => c.Id == CourseId)?.Assignments.FirstOrDefault(a => a.Id == AssignmentId));
	}

	private bool IsTextFile(string filePath)
	{
		if (string.IsNullOrWhiteSpace(filePath))
			return false;

		string extension = Path.GetExtension(filePath).ToLower();
		string[] textExtensions = { ".txt", ".md", ".csv", ".json", ".xml", ".html", ".css", ".js", ".cs", ".py", ".java", ".cpp", ".h" };
		return textExtensions.Contains(extension);
	}

	private void OnOpenFileClicked(object sender, EventArgs e)
	{
		if (!string.IsNullOrWhiteSpace(currentSubmission?.FilePath))
		{
			try
			{
				var processStartInfo = new System.Diagnostics.ProcessStartInfo
				{
					FileName = currentSubmission.FilePath,
					UseShellExecute = true
				};
				System.Diagnostics.Process.Start(processStartInfo);
			}
			catch
			{
				// Failed to open file
			}
		}
	}

	private void GoBackClicked(object sender, EventArgs e)
	{
		Shell.Current.GoToAsync($"//StudentGrades?studentId={StudentId}&courseId={CourseId}");
	}
}