using System;
using System.Collections.Generic;
using System.Text;

namespace CLI.LMS.Model
{
	public class AssignmentComment
	{
		public int Id { get; set; }
		public int StudentId { get; set; }       // whose conversation this message belongs to
		public string AuthorRole { get; set; }   // "Student" or "Instructor"
		public int AuthorId { get; set; }
		public string AuthorName { get; set; }
		public string Text { get; set; }
		public string Date { get; set; }
	}
}