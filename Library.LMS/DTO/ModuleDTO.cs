using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CLI.LMS.Model;

namespace Library.LMS.DTO
{
	/// <summary>
	/// One item inside a module. ContentPlus is abstract, so the JSON needs to say which
	/// kind it is: ContentType is "Page", "File" or "Assignment". Only the fields for that
	/// kind are filled in; the rest stay null.
	/// </summary>
	public class ContentPlusDTO
	{
		public int Id { get; set; }
		public string? Name { get; set; }
		public string? ContentType { get; set; }

		// Page
		public string? Text { get; set; }

		// FilePlus
		public string? FilePath { get; set; }

		// AssignPlus: the assignment is referenced by Id; the course holds the assignment itself
		public int? AssignmentId { get; set; }

		public ContentPlusDTO() { }

		public ContentPlusDTO(ContentPlus content)
		{
			if (content == null) return;
			Id = content.Id;
			Name = content.Name;

			switch (content)
			{
				case CLI.LMS.Model.Page page:
					ContentType = "Page";
					Text = page.Content;
					break;
				case FilePlus file:
					ContentType = "File";
					FilePath = file.FilePath;
					break;
				case AssignPlus assignPlus:
					ContentType = "Assignment";
					AssignmentId = assignPlus.Assignment?.Id;
					break;
			}
		}

		/// <summary>
		/// Rebuilds the right ContentPlus subclass. courseAssignments is the course's own
		/// assignment list, so an "Assignment" item points at the same Assignment object the
		/// course holds. Returns null for a ContentType it doesn't know.
		/// </summary>
		public ContentPlus ToModel(IEnumerable<Assignment> courseAssignments)
		{
			switch (ContentType)
			{
				case "Page":
					return new CLI.LMS.Model.Page { Id = Id, Name = Name, Content = Text };
				case "File":
					return new FilePlus { Id = Id, Name = Name, FilePath = FilePath };
				case "Assignment":
					return new AssignPlus
					{
						Id = Id,
						Name = Name,
						Assignment = AssignmentId.HasValue
							? courseAssignments?.FirstOrDefault(a => a.Id == AssignmentId.Value)
							: null
					};
				default:
					return null;
			}
		}
	}

	public class ModuleDTO
	{
		public int Id { get; set; }
		public List<ContentPlusDTO> Content { get; set; } = new List<ContentPlusDTO>();

		public ModuleDTO() { }

		public ModuleDTO(Module module)
		{
			if (module == null) return;
			Id = module.Id;
			Content = module.Content?
				.Select(c => new ContentPlusDTO(c))
				.ToList() ?? new List<ContentPlusDTO>();
		}

		public Module ToModel(IEnumerable<Assignment> courseAssignments)
		{
			return new Module
			{
				Id = Id,
				Content = Content?
					.Select(c => c.ToModel(courseAssignments))
					.Where(c => c != null)
					.ToList() ?? new List<ContentPlus>()
			};
		}
	}
}