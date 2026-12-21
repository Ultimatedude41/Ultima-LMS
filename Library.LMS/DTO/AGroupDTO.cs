using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CLI.LMS.Model;

namespace Library.LMS.DTO
{
	/// <summary>
	/// An assignment group as it travels over the API. A group lists assignments the course
	/// already holds, so it only carries their Ids; ToModel links them back to the course's own
	/// Assignment objects (the same objects the rest of the app uses, quizzes included).
	/// </summary>
	public class AGroupDTO
	{
		public int Id { get; set; }
		public string? Name { get; set; }
		public double Weight { get; set; }
		public List<int> AssignmentIds { get; set; } = new List<int>();

		public AGroupDTO() { }

		public AGroupDTO(AGroup group)
		{
			if (group == null) return;
			Id = group.Id;
			Name = group.Name;
			Weight = group.Weight;
			AssignmentIds = group.Assignments?.Select(a => a.Id).ToList() ?? new List<int>();
		}

		public AGroup ToModel(IEnumerable<Assignment> courseAssignments)
		{
			return new AGroup
			{
				Id = Id,
				Name = Name,
				Weight = Weight,
				Assignments = AssignmentIds?
					.Distinct()
					.Select(id => courseAssignments?.FirstOrDefault(a => a.Id == id))
					.Where(a => a != null)
					.ToList() ?? new List<Assignment>()
			};
		}
	}
}