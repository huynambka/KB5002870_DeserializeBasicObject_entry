using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A9A RID: 2714
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("9CACAA86-536C-4453-BA0A-1D6E13AF96F4")]
	internal class SPSolutionDailyResourceUsageJobDefinition : SPJobDefinition
	{
		// Token: 0x0600738F RID: 29583 RVA: 0x00354139 File Offset: 0x00352339
		public SPSolutionDailyResourceUsageJobDefinition()
		{
		}

		// Token: 0x06007390 RID: 29584 RVA: 0x00354141 File Offset: 0x00352341
		public SPSolutionDailyResourceUsageJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication, null, SPJobLockType.ContentDatabase)
		{
		}

		// Token: 0x17002171 RID: 8561
		// (get) Token: 0x06007391 RID: 29585 RVA: 0x0035414D File Offset: 0x0035234D
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleSolutionDailyResourceUsage", new object[0]);
			}
		}

		// Token: 0x06007392 RID: 29586 RVA: 0x00354160 File Offset: 0x00352360
		public override void Execute(Guid targetInstanceId)
		{
			SPWebApplication spwebApplication = base.Parent as SPWebApplication;
			SPContentDatabase spcontentDatabase = spwebApplication.ContentDatabases[targetInstanceId];
			SPSolutionDailyResourceUsageProcessor spsolutionDailyResourceUsageProcessor = new SPSolutionDailyResourceUsageProcessor(spcontentDatabase.SqlSession);
			spsolutionDailyResourceUsageProcessor.Execute();
		}

		// Token: 0x17002172 RID: 8562
		// (get) Token: 0x06007393 RID: 29587 RVA: 0x00354198 File Offset: 0x00352398
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPSolutionDailyResourceUsageJobDescription", new object[0]);
			}
		}

		// Token: 0x17002173 RID: 8563
		// (get) Token: 0x06007394 RID: 29588 RVA: 0x003541AA File Offset: 0x003523AA
		public override bool EnableBackup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x040042DD RID: 17117
		internal const string DefaultName = "job-solution-daily-resource-usage";
	}
}
