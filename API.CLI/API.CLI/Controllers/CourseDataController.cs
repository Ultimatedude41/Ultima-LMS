using API.CLI.Enterprise;
using CLI.LMS.Model;
using Library.LMS.DTO;
using Microsoft.AspNetCore.Mvc;
using API.CLI.Database;
using API.CLI.Enterprise;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;

namespace API.CLI.Controllers
{
	[ApiController]
	[Route("[controller]")]
	public class CourseDataController : ControllerBase
	{

		[HttpGet]
		public IEnumerable<CourseDTO> Get()
		{
			return new CourseDataEC().Courses.Select(c => new CourseDTO(c)).ToList();
		}

		[HttpDelete("{id}")]
		public CourseDTO? Delete(int id)
		{
			var deleted = new CourseDataEC().Delete(id);
			return deleted == null ? null : new CourseDTO(deleted);
		}

		[HttpPost]
		public CourseDTO? AddOrUpdate([FromBody] CourseDTO course)
		{
			// convert first, so CourseDataEC keeps working on a normal Course as before
			var saved = new CourseDataEC().AddOrUpdate(course.ToModel());
			return saved == null ? null : new CourseDTO(saved);
		}
	}
}