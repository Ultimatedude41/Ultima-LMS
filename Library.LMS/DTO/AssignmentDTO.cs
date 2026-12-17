using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CLI.LMS.Model;

namespace Library.LMS.DTO
{
	/// <summary>
	/// An assignment as it travels over the API. Quiz is a subclass of Assignment, so inside a
	/// List&lt;Assignment&gt; the JSON loses its Question; Type says which one it is
	/// ("Assignment" or "Quiz") and Question is only filled in for a quiz.
	/// Submissions go through as the plain model.
	/// </summary>
	public class AssignmentDTO
	{
		public int Id { get; set; }
		public string? Name { get; set; }
		public string? Description { get; set; }
		public int AvailablePoints { get; set; }
		public string? DueDate { get; set; }
		public List<Submission> Submissions { get; set; } = new List<Submission>();
		public List<AssignmentComment> Comments { get; set; } = new List<AssignmentComment>();

		public string? Type { get; set; } = "Assignment";
		public string? Question { get; set; }

		public AssignmentDTO() { }

		public AssignmentDTO(Assignment assignment)
		{
			if (assignment == null) return;
			Id = assignment.Id;
			Name = assignment.Name;
			Description = assignment.Description;
			AvailablePoints = assignment.AvailablePoints;
			DueDate = assignment.DueDate;
			Submissions = assignment.Submissions ?? new List<Submission>();
			Comments = assignment.Comments ?? new List<AssignmentComment>();

			if (assignment is Quiz quiz)
			{
				Type = "Quiz";
				Question = quiz.Question;
			}
		}

		public Assignment ToModel()
		{
			Assignment assignment = Type == "Quiz"
				? new Quiz { Question = Question }
				: new Assignment();

			assignment.Id = Id;
			assignment.Name = Name;
			assignment.Description = Description;
			assignment.AvailablePoints = AvailablePoints;
			assignment.DueDate = DueDate;
			assignment.Submissions = Submissions ?? new List<Submission>();
			assignment.Comments = Comments ?? new List<AssignmentComment>();
			return assignment;
		}
	}
}