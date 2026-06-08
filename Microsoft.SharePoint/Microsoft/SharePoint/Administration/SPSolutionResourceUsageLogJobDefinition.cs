using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A99 RID: 2713
	[Guid("D9777EF0-4E18-44CD-8BB6-FAA11536044A")]
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal class SPSolutionResourceUsageLogJobDefinition : SPJobDefinition
	{
		// Token: 0x06007388 RID: 29576 RVA: 0x00354084 File Offset: 0x00352284
		public SPSolutionResourceUsageLogJobDefinition()
		{
		}

		// Token: 0x06007389 RID: 29577 RVA: 0x0035408C File Offset: 0x0035228C
		public SPSolutionResourceUsageLogJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication, null, SPJobLockType.ContentDatabase)
		{
		}

		// Token: 0x1700216E RID: 8558
		// (get) Token: 0x0600738A RID: 29578 RVA: 0x00354098 File Offset: 0x00352298
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleSolutionResourceUsageLog", new object[0]);
			}
		}

		// Token: 0x0600738B RID: 29579 RVA: 0x003540AC File Offset: 0x003522AC
		public override void Execute(Guid targetInstanceId)
		{
			SPWebApplication spwebApplication = base.Parent as SPWebApplication;
			SPContentDatabase spcontentDatabase = spwebApplication.ContentDatabases[targetInstanceId];
			SPSolutionResourceUsageLogProcessor spsolutionResourceUsageLogProcessor = new SPSolutionResourceUsageLogProcessor(spcontentDatabase.SqlSession);
			spsolutionResourceUsageLogProcessor.Execute();
		}

		// Token: 0x1700216F RID: 8559
		// (get) Token: 0x0600738C RID: 29580 RVA: 0x003540E4 File Offset: 0x003522E4
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPSolutionResourceUsageLogJobDescription", new object[0]);
			}
		}

		// Token: 0x17002170 RID: 8560
		// (get) Token: 0x0600738D RID: 29581 RVA: 0x003540F6 File Offset: 0x003522F6
		public override bool EnableBackup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600738E RID: 29582 RVA: 0x003540FC File Offset: 0x003522FC
		protected override void OnPreCreate()
		{
			base.OnPreCreate();
			bool valueOrDefault = base.Farm.InitializationSettings.GetValueOrDefault<bool>("SchResourceUsageLogTimerJobs", true);
			if (valueOrDefault)
			{
				base.Schedule = SPSchedule.FromString("every 3 minutes between 0 and 59");
			}
		}

		// Token: 0x040042DC RID: 17116
		internal const string DefaultName = "job-solution-resource-usage-log";
	}
}
