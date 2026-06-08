using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Health
{
	// Token: 0x02000ADE RID: 2782
	[Guid("1C52BB8A-10F0-46be-9808-FAFDD1130891")]
	internal class SPHealthAnalyzerJobDefinition : SPJobDefinition
	{
		// Token: 0x0600755A RID: 30042 RVA: 0x0036026E File Offset: 0x0035E46E
		public SPHealthAnalyzerJobDefinition()
		{
		}

		// Token: 0x0600755B RID: 30043 RVA: 0x00360278 File Offset: 0x0035E478
		internal SPHealthAnalyzerJobDefinition(SPService service, SPHealthCheckScope scope, SPHealthCheckSchedule schedule)
			: base("job-health-analyzer", service, null, (scope == SPHealthCheckScope.All) ? SPJobLockType.None : SPJobLockType.Job)
		{
			ULS.SendTraceTag(846083176U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "Creating a new health analyzer job definition.");
			this.m_HealthCheckSchedule = schedule;
			this.m_HealthCheckScope = scope;
			SPSchedule spschedule;
			string text;
			SPHealthAnalyzerJobDefinition.GetScheduleString(schedule, out spschedule, out text);
			base.Schedule = spschedule;
			this.Name = SPHealthAnalyzerJobDefinition.GenerateName(service, scope, text);
		}

		// Token: 0x17002207 RID: 8711
		// (get) Token: 0x0600755C RID: 30044 RVA: 0x003602E0 File Offset: 0x0035E4E0
		public override string DisplayName
		{
			get
			{
				SPSchedule spschedule;
				string text;
				SPHealthAnalyzerJobDefinition.GetScheduleString(this.m_HealthCheckSchedule, out spschedule, out text);
				return SPResource.GetString("HealthAnalysisJobTitle", new object[]
				{
					text,
					base.Service.TypeName,
					SPHealthAnalyzer.GetLocalizedScope(this.m_HealthCheckScope)
				});
			}
		}

		// Token: 0x17002208 RID: 8712
		// (get) Token: 0x0600755D RID: 30045 RVA: 0x0036032E File Offset: 0x0035E52E
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPHealthAnalyzerJobDefinitionJobDescription", new object[0]);
			}
		}

		// Token: 0x0600755E RID: 30046 RVA: 0x00360340 File Offset: 0x0035E540
		public override void Execute(Guid targetInstanceId)
		{
			SPHealthAnalyzer.ExecuteScheduledRulesFromLibrary(this.m_HealthCheckSchedule, this.m_HealthCheckScope, base.Service);
		}

		// Token: 0x0600755F RID: 30047 RVA: 0x0036035A File Offset: 0x0035E55A
		internal static void Ensure(string schedule, string scope, string serviceType)
		{
			if (string.IsNullOrEmpty(schedule) || string.IsNullOrEmpty(scope) || string.IsNullOrEmpty(serviceType))
			{
				return;
			}
			SPHealthAnalyzerJobDefinition.Ensure(SPHealthAnalyzer.ParseSchedule(schedule), SPHealthAnalyzer.ParseScope(scope), SPHealthAnalyzer.ParseService(serviceType));
		}

		// Token: 0x06007560 RID: 30048 RVA: 0x0036038C File Offset: 0x0035E58C
		internal static void Ensure(SPHealthCheckSchedule schedule, SPHealthCheckScope scope, Type serviceType)
		{
			if (schedule == SPHealthCheckSchedule.OnDemand)
			{
				ULS.SendTraceTag(846083177U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "Skipping timer job creation because the job schedule is set to {0}.", new object[] { schedule.ToString() });
				return;
			}
			ULS.SendTraceTag(846083178U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "Creating a health rule timer job.");
			if (serviceType == null)
			{
				serviceType = typeof(SPTimerService);
			}
			if (!serviceType.IsSubclassOf(typeof(SPService)))
			{
				throw new ArgumentException("serviceType");
			}
			SPPersistedTypeCollection<SPService> sppersistedTypeCollection = new SPPersistedTypeCollection<SPService>(SPFarm.Local, serviceType);
			foreach (SPService spservice in sppersistedTypeCollection)
			{
				SPHealthAnalyzerJobDefinition sphealthAnalyzerJobDefinition = new SPHealthAnalyzerJobDefinition(spservice, scope, schedule);
				sphealthAnalyzerJobDefinition.Update(true);
			}
		}

		// Token: 0x06007561 RID: 30049 RVA: 0x00360468 File Offset: 0x0035E668
		private static string GenerateName(SPService service, SPHealthCheckScope scope, string schedule)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "{0}-{1}-{2}-health-analysis-job", new object[]
			{
				schedule.ToLowerInvariant(),
				scope.ToString().ToLowerInvariant(),
				service.GetType().Name.ToLowerInvariant()
			});
			ULS.SendTraceTag(846083179U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "The new health analyzer job definition will be named {0}.", new object[] { text });
			return text;
		}

		// Token: 0x06007562 RID: 30050 RVA: 0x003604E0 File Offset: 0x0035E6E0
		private static void GetScheduleString(SPHealthCheckSchedule schedule, out SPSchedule systemSchedule, out string friendlyString)
		{
			friendlyString = SPHealthAnalyzer.GetLocalizedSchedule(schedule);
			switch (schedule)
			{
			case SPHealthCheckSchedule.Hourly:
				systemSchedule = new SPHourlySchedule();
				return;
			case SPHealthCheckSchedule.Daily:
				systemSchedule = new SPDailySchedule();
				return;
			case SPHealthCheckSchedule.Weekly:
				systemSchedule = new SPWeeklySchedule();
				return;
			case SPHealthCheckSchedule.Monthly:
				systemSchedule = new SPMonthlySchedule();
				return;
			default:
				throw new ArgumentException("schedule");
			}
		}

		// Token: 0x040043BE RID: 17342
		[Persisted]
		private SPHealthCheckSchedule m_HealthCheckSchedule;

		// Token: 0x040043BF RID: 17343
		[Persisted]
		private SPHealthCheckScope m_HealthCheckScope;
	}
}
