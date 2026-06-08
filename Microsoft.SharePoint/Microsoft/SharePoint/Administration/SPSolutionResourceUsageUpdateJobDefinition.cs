using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A9B RID: 2715
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("B2930EB1-4B06-473B-8DA8-B90F4BB1E532")]
	internal class SPSolutionResourceUsageUpdateJobDefinition : SPJobDefinition
	{
		// Token: 0x06007395 RID: 29589 RVA: 0x003541AD File Offset: 0x003523AD
		public SPSolutionResourceUsageUpdateJobDefinition()
		{
		}

		// Token: 0x06007396 RID: 29590 RVA: 0x003541B5 File Offset: 0x003523B5
		public SPSolutionResourceUsageUpdateJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication, null, SPJobLockType.ContentDatabase)
		{
		}

		// Token: 0x17002174 RID: 8564
		// (get) Token: 0x06007397 RID: 29591 RVA: 0x003541C1 File Offset: 0x003523C1
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleSolutionResourceUsageUpdate", new object[0]);
			}
		}

		// Token: 0x06007398 RID: 29592 RVA: 0x003541D4 File Offset: 0x003523D4
		public override void Execute(Guid targetInstanceId)
		{
			SPWebApplication spwebApplication = base.Parent as SPWebApplication;
			SPContentDatabase spcontentDatabase = spwebApplication.ContentDatabases[targetInstanceId];
			SPSolutionResourceUsageUpdateProcessor spsolutionResourceUsageUpdateProcessor = new SPSolutionResourceUsageUpdateProcessor(spcontentDatabase.SqlSession);
			spsolutionResourceUsageUpdateProcessor.Execute();
		}

		// Token: 0x17002175 RID: 8565
		// (get) Token: 0x06007399 RID: 29593 RVA: 0x0035420C File Offset: 0x0035240C
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPSolutionResourceUsageUpdateJobDescription", new object[0]);
			}
		}

		// Token: 0x17002176 RID: 8566
		// (get) Token: 0x0600739A RID: 29594 RVA: 0x0035421E File Offset: 0x0035241E
		public override bool EnableBackup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600739B RID: 29595 RVA: 0x00354224 File Offset: 0x00352424
		protected override void OnPreCreate()
		{
			base.OnPreCreate();
			bool valueOrDefault = base.Farm.InitializationSettings.GetValueOrDefault<bool>("SchResourceUsageUpdateTimerJobs", true);
			if (valueOrDefault)
			{
				base.Schedule = SPSchedule.FromString("every 5 minutes between 0 and 59");
			}
		}

		// Token: 0x040042DE RID: 17118
		internal const string DefaultName = "job-solution-resource-usage-update";
	}
}
