using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CLI.LMS.Model;
using Library.LMS.DTO;
using Newtonsoft.Json;
using Library.eCommerce.Utilities;

namespace Library.LMS.Services
{
	public class CourseServiceProxy
	{
		private static CourseServiceProxy? instance;
		private static object instanceLock = new object();

		public static CourseServiceProxy Current
		{
			get
			{
				lock (instanceLock)
				{
					if (instance == null)
					{
						instance = new CourseServiceProxy();
					}
				}
				return instance;
			}
		}

		private List<Course> courses;
		public List<Course> Courses => courses;

		private CourseServiceProxy()
		{
			// Try to load courses from API; fall back to seeded data if API not available
			try
			{
				var stringFromAPI = new WebRequestHandler().Get("/CourseData").Result;
				if (!string.IsNullOrWhiteSpace(stringFromAPI) && !stringFromAPI.StartsWith("ERROR", StringComparison.OrdinalIgnoreCase))
				{
					var courseDTOs = JsonConvert.DeserializeObject<List<CourseDTO>>(stringFromAPI) ?? new List<CourseDTO>();
					courses = courseDTOs.Select(c => c.ToModel()).ToList();
					return;
				}
			}
			catch
			{
				// ignore and fall back to seeded data
			}

			// Fallback seeded data (local-only) to ensure app has initial courses when API unreachable
			var assignments = AssignmentServiceProxy.Current.Assignments;
			var modules = ModuleServiceProxy.Current.Modules;
			var agroups = AGroupServiceProxy.Current.AGroups;

			courses = new List<Course>
			{
				new Course { Id = 1, Name = "Introduction to Programming", Code = "CS101", Semester = "Spring 2026", Section = "A", Description = "Learn the basics of programming", Modules = new List<Module> { modules[0] }, Assignments = new List<Assignment> { assignments[0], assignments[3], assignments[6] }, AGroups = new List<AGroup> { agroups[0], agroups[3], agroups[6] }  },
				new Course { Id = 2, Name = "Chemistry I", Code = "CHEM101", Semester = "Spring 2026", Section = "B", Description = "Properties of atoms and physical states of matter", Modules = new List<Module> { modules[1] }, Assignments = new List<Assignment> { assignments[1], assignments[4], assignments[7] }, AGroups = new List<AGroup> { agroups[1], agroups[4], agroups[7] }  },
				new Course { Id = 3, Name = "Elementary Japanese I", Code = "JPN112", Semester = "Fall 2025", Section = "A", Description = "Fundamental Japanese grammar, vocabulary, and writing", Modules = new List<Module> { modules[2] }, Assignments = new List<Assignment> { assignments[2], assignments[5], assignments[8] }, AGroups = new List<AGroup> { agroups[2], agroups[5], agroups[8] }  }
			};

			// Add welcome announcements to all preloaded courses
			foreach (var course in courses)
			{
				var welcomeAnnouncement = new Announcement
				{
					Title = $"Welcome to {course.Name}!",
					Message = "Check this space regularly for important updates and announcements throughout the semester.",
					PostDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
				};
				AnnouncementServiceProxy.Current.Add(welcomeAnnouncement);
				course.Announcements.Add(welcomeAnnouncement);
			}
		}

		public Course? AddOrUpdate(Course? course)
		{
			if (course == null) return null;

			try
			{
				var stringFromAPI = new WebRequestHandler().Post("/CourseData", new CourseDTO(course)).Result;
				if (!string.IsNullOrWhiteSpace(stringFromAPI) && !stringFromAPI.StartsWith("ERROR", StringComparison.OrdinalIgnoreCase))
				{
					var courseFromAPI = JsonConvert.DeserializeObject<CourseDTO>(stringFromAPI)?.ToModel();
					if (courseFromAPI != null)
					{
						// Sync returned students into the StudentServiceProxy cache to keep client caches consistent
						try
						{
							foreach (var s in courseFromAPI.Students ?? new List<Student>())
							{
								StudentServiceProxy.Current.AddOrUpdate(s);
							}
						}
						catch
						{
							// ignore sync failures
						}

						var existing = courses.FirstOrDefault(c => c.Id == courseFromAPI.Id);
						if (existing != null)
						{
							var index = courses.IndexOf(existing);
							courses.RemoveAt(index);
							courses.Insert(index, courseFromAPI);
						}
						else
						{
							courses.Add(courseFromAPI);
						}
						return courseFromAPI;
					}
					return course;
				}
				else
				{
					// API returned error - fall back to local behavior
					throw new InvalidOperationException("API error while adding/updating course");
				}
			}
			catch
			{
				// If API fails, fall back to local add/update
				var existing = courses.FirstOrDefault(c => c.Id == course.Id);
				if (existing != null)
				{
					var index = courses.IndexOf(existing);
					courses.RemoveAt(index);
					courses.Insert(index, course);
				}
				else
				{
					course.Id = NextKey;
					courses.Add(course);
				}
				return course;
			}
		}

		public Course? Delete(Course? course)
		{
			if (course == null) return null;

			try
			{
				var stringResponse = new WebRequestHandler().Delete($"/CourseData/{course.Id}").Result;
				if (!string.IsNullOrWhiteSpace(stringResponse) && !stringResponse.StartsWith("ERROR", StringComparison.OrdinalIgnoreCase))
				{
					// assume success
					courses.RemoveAll(c => c.Id == course.Id);
					return course;
				}
				// API reported error - do not remove locally
				return null;
			}
			catch
			{
				// fallback: remove locally
				courses.Remove(course);
				return course;
			}
		}

		public int NextKey
		{
			get
			{
				if (Courses.Any())
				{
					return Courses.Select(i => i.Id).Max() + 1;
				}
				return 1;
			}
		}
	}
}