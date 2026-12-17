using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CLI.LMS.Model;
using Library.LMS.DTO;

namespace Library.LMS.DTO
{
	/// <summary>
	/// The whole course as it travels over the API. It carries every property of Course,
	/// because saving a course replaces the stored one: anything left out here would be
	/// wiped on the server. Only Modules is converted (ModuleDTO), since module content is
	/// abstract; the other lists go through exactly as they did before.
	/// </summary>
	public class CourseDTO
	{
		public int Id { get; set; }
		public string? Name { get; set; }
		public string? Code { get; set; }
		public string? Description { get; set; }
		public string? Semester { get; set; }
		public string? Section { get; set; }
		public double GradeRangeA { get; set; } = 90;
		public double GradeRangeB { get; set; } = 80;
		public double GradeRangeC { get; set; } = 70;
		public double GradeRangeD { get; set; } = 60;
		public DateTime? SemesterStart { get; set; }
		public DateTime? SemesterEnd { get; set; }

		public List<ModuleDTO> Modules { get; set; } = new List<ModuleDTO>();
		public List<AssignmentDTO> Assignments { get; set; } = new List<AssignmentDTO>();
		public List<Student> Students { get; set; } = new List<Student>();
		public List<AGroupDTO> AGroups { get; set; } = new List<AGroupDTO>();
		public List<Announcement> Announcements { get; set; } = new List<Announcement>();

		public CourseDTO() { }

		public CourseDTO(Course course)
		{
			if (course == null) return;
			Id = course.Id;
			Name = course.Name;
			Code = course.Code;
			Description = course.Description;
			Semester = course.Semester;
			Section = course.Section;
			GradeRangeA = course.GradeRangeA;
			GradeRangeB = course.GradeRangeB;
			GradeRangeC = course.GradeRangeC;
			GradeRangeD = course.GradeRangeD;
			SemesterStart = course.SemesterStart;
			SemesterEnd = course.SemesterEnd;

			Modules = course.Modules?.Select(m => new ModuleDTO(m)).ToList() ?? new List<ModuleDTO>();
			Assignments = course.Assignments?.Select(a => new AssignmentDTO(a)).ToList() ?? new List<AssignmentDTO>();
			Students = course.Students ?? new List<Student>();
			AGroups = course.AGroups?.Select(g => new AGroupDTO(g)).ToList() ?? new List<AGroupDTO>();
			Announcements = course.Announcements ?? new List<Announcement>();
		}

		public Course ToModel()
		{
			var assignments = Assignments?.Select(a => a.ToModel()).ToList() ?? new List<Assignment>();

			return new Course
			{
				Id = Id,
				Name = Name,
				Code = Code,
				Description = Description,
				Semester = Semester,
				Section = Section,
				GradeRangeA = GradeRangeA,
				GradeRangeB = GradeRangeB,
				GradeRangeC = GradeRangeC,
				GradeRangeD = GradeRangeD,
				SemesterStart = SemesterStart,
				SemesterEnd = SemesterEnd,

				// module assignment links are re-matched to this course's own assignments
				Modules = Modules?.Select(m => m.ToModel(assignments)).ToList() ?? new List<Module>(),
				Assignments = assignments,
				Students = Students ?? new List<Student>(),
				// groups are linked back to this course's own assignments
				AGroups = AGroups?.Select(g => g.ToModel(assignments)).ToList() ?? new List<AGroup>(),
				Announcements = Announcements ?? new List<Announcement>()
			};
		}
	}
}