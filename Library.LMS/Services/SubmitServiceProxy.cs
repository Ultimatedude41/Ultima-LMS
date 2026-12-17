using System;
using System.Collections.Generic;
using System.Text;
using CLI.LMS.Model;

namespace Library.LMS.Services
{
	public class SubmitServiceProxy
	{
		private List<Submission> submissions;
		public List<Submission> Submissions
		{
			get
			{
				return submissions;
			}
			set
			{
				if (submissions != value)
				{
					submissions = value;
				}
			}
		}

		private static SubmitServiceProxy? instance;
		private static object instanceLock = new object();

		public static SubmitServiceProxy Current
		{
			get
			{
				lock (instanceLock)
				{
					if (instance == null)
					{
						instance = new SubmitServiceProxy();
					}
				}
				return instance;
			}
		}

		private SubmitServiceProxy()
		{
			submissions = new List<Submission>();
			// No preloaded submissions - students will create them
		}

		public void Add(Submission submission)
		{
			submission.Id = NextKey;
			Submissions.Add(submission);
		}

		public int NextKey
		{
			get
			{
				// Ids stay unique across every course: this list plus the submissions the loaded
				// courses already hold (this list starts empty on every launch)
				var ids = Submissions.Select(s => s.Id)
					.Concat(CourseServiceProxy.Current.Courses
						.SelectMany(c => c.Assignments ?? new List<Assignment>())
						.SelectMany(a => a.Submissions ?? new List<Submission>())
						.Select(s => s.Id));
				return ids.DefaultIfEmpty(0).Max() + 1;
			}
		}
	}
}