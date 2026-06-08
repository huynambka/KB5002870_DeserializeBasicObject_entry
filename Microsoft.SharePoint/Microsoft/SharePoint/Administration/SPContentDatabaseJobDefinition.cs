using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020002B8 RID: 696
	[Guid("66A59C0B-31C7-42FF-B2D4-B62D935BBCF4")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class SPContentDatabaseJobDefinition : SPPausableJobDefinition
	{
		// Token: 0x060022C4 RID: 8900 RVA: 0x001E3F61 File Offset: 0x001E2161
		protected SPContentDatabaseJobDefinition()
		{
		}

		// Token: 0x060022C5 RID: 8901 RVA: 0x001E3F79 File Offset: 0x001E2179
		protected SPContentDatabaseJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication, null, SPJobLockType.ContentDatabase)
		{
		}

		// Token: 0x1700089A RID: 2202
		// (get) Token: 0x060022C6 RID: 8902 RVA: 0x001E3F98 File Offset: 0x001E2198
		protected bool ReachedDailyScheduleHourLimit
		{
			get
			{
				bool flag = false;
				TimeSpan timeSpan = DateTime.UtcNow - base.RunNowTime;
				if (this.DailyScheduleLimitInHours > 0 && base.Schedule is SPDailySchedule && timeSpan.TotalHours < 24.0)
				{
					SPDailySchedule spdailySchedule = base.Schedule as SPDailySchedule;
					int beginHour = spdailySchedule.BeginHour;
					int hour = DateTime.Now.Hour;
					int num = hour - beginHour;
					if (num < 0)
					{
						num += 24;
					}
					if (num >= this.DailyScheduleLimitInHours)
					{
						flag = true;
					}
				}
				return flag;
			}
		}

		// Token: 0x060022C7 RID: 8903 RVA: 0x001E4024 File Offset: 0x001E2224
		public override void Execute(SPJobState jobState)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("ContentDatabaseJob", TaggingUtilities.ReserveTag(7222922U), TaggingUtilities.ReserveTag(7222923U), TaggingUtilities.ReserveTag(7222924U), SPLogType.Diagnostic, null))
			{
				try
				{
					if (jobState == null)
					{
						string text = string.Format("JobState for ContentDatabaseJob {0} was null", this.Name);
						Dictionary<string, object> dictionary = new Dictionary<string, object>
						{
							{ "Name", this.Name },
							{ "ContentDBId", null }
						};
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7222925U), text, dictionary);
						throw new ArgumentNullException("jobState");
					}
					SPContentDatabase spcontentDatabase = base.Farm.GetObject(jobState.TargetInstanceId) as SPContentDatabase;
					if (spcontentDatabase == null)
					{
						string text2 = string.Format("Instance {0} of SPContentDatabase for ContentDatabaseJob {1} was null", jobState.TargetInstanceId, this.Name);
						Dictionary<string, object> dictionary2 = new Dictionary<string, object>
						{
							{ "Name", this.Name },
							{ "ContentDBId", jobState.TargetInstanceId }
						};
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7222926U), text2, dictionary2);
					}
					else if (this.ReachedDailyScheduleHourLimit)
					{
						ULS.SendTraceTag(5002206U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0} for [{1}]: skip executing content database job because reached daily hour limit.", new object[] { this.Name, spcontentDatabase });
						string text3 = string.Format("{0} for [{1}]: skip executing content database job because reached daily hour limit.", this.Name, jobState.TargetInstanceId);
						Dictionary<string, object> dictionary3 = new Dictionary<string, object>
						{
							{ "Name", this.Name },
							{ "ContentDBId", jobState.TargetInstanceId }
						};
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7222927U), text3, dictionary3);
					}
					else
					{
						this.Execute(spcontentDatabase, jobState);
						Dictionary<string, object> dictionary4 = new Dictionary<string, object>
						{
							{ "Name", this.Name },
							{ "ContentDBId", jobState.TargetInstanceId }
						};
						spreliabilityMonitor.Success(dictionary4);
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw ex;
				}
			}
		}

		// Token: 0x060022C8 RID: 8904
		public abstract void Execute(SPContentDatabase contentDatabase, SPJobState jobState);

		// Token: 0x060022C9 RID: 8905 RVA: 0x001E4278 File Offset: 0x001E2478
		public static bool CanProcessContentDatabase(SPContentDatabase contentDatabase)
		{
			return SPContentDatabaseLockManager.CanProcessContentDatabase(contentDatabase);
		}

		// Token: 0x1700089B RID: 2203
		// (get) Token: 0x060022CA RID: 8906 RVA: 0x001E4280 File Offset: 0x001E2480
		// (set) Token: 0x060022CB RID: 8907 RVA: 0x001E4288 File Offset: 0x001E2488
		public long FetchLimit
		{
			get
			{
				return this.m_fetchlimit;
			}
			set
			{
				this.m_fetchlimit = value;
			}
		}

		// Token: 0x1700089C RID: 2204
		// (get) Token: 0x060022CC RID: 8908 RVA: 0x001E4291 File Offset: 0x001E2491
		// (set) Token: 0x060022CD RID: 8909 RVA: 0x001E4299 File Offset: 0x001E2499
		public int JobRunTime
		{
			get
			{
				return this.m_jobruntime;
			}
			set
			{
				this.m_jobruntime = value;
			}
		}

		// Token: 0x1700089D RID: 2205
		// (get) Token: 0x060022CE RID: 8910 RVA: 0x001E42A2 File Offset: 0x001E24A2
		// (set) Token: 0x060022CF RID: 8911 RVA: 0x001E42AA File Offset: 0x001E24AA
		public int DailyScheduleLimitInHours
		{
			get
			{
				return this.m_dailyScheduleLimitInHours;
			}
			set
			{
				if (value < 0 || value >= 24)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_dailyScheduleLimitInHours = value;
			}
		}

		// Token: 0x0400173D RID: 5949
		[Persisted]
		private long m_fetchlimit = 100L;

		// Token: 0x0400173E RID: 5950
		[Persisted]
		private int m_jobruntime = 2;

		// Token: 0x0400173F RID: 5951
		[Persisted]
		private int m_dailyScheduleLimitInHours;
	}
}
