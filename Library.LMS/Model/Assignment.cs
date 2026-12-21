using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace CLI.LMS.Model
{
	public class Assignment
	{
		public int Id { get; set; }
		public string Name { get; set; }
		public string Description { get; set; }
		public int AvailablePoints { get; set; }
		public string DueDate { get; set; }
		public List<Submission> Submissions { get; set; } = new List<Submission>();
		public List<AssignmentComment> Comments { get; set; } = new List<AssignmentComment>();

		// Adds one message to the conversation between the instructor and a student on this assignment
		public AssignmentComment AddComment(int studentId, string authorRole, int authorId, string authorName, string text)
		{
			Comments ??= new List<AssignmentComment>();
			var comment = new AssignmentComment
			{
				Id = Comments.Count == 0 ? 1 : Comments.Max(c => c.Id) + 1,
				StudentId = studentId,
				AuthorRole = authorRole,
				AuthorId = authorId,
				AuthorName = authorName,
				Text = text,
				Date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
			};
			Comments.Add(comment);
			return comment;
		}

		public override string ToString()
		{
			return $"[{Id}] [Assignment] {Name} - {Description} (Points: {AvailablePoints}, Due: {DueDate})";
		}

		public string Display => ToString() ?? string.Empty;
	}
}