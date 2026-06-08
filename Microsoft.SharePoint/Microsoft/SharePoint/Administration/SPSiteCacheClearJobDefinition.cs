using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009CF RID: 2511
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("4011FE03-0881-4211-8709-4BABC8A50EA2")]
	internal class SPSiteCacheClearJobDefinition : SPJobDefinition
	{
		// Token: 0x17001D80 RID: 7552
		// (get) Token: 0x060067F2 RID: 26610 RVA: 0x0030F034 File Offset: 0x0030D234
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleSiteLookupClear", new object[0]);
			}
		}

		// Token: 0x17001D81 RID: 7553
		// (get) Token: 0x060067F3 RID: 26611 RVA: 0x0030F046 File Offset: 0x0030D246
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPSiteCacheClearJobDefinitionJobDescription", new object[0]);
			}
		}

		// Token: 0x060067F4 RID: 26612 RVA: 0x0030F058 File Offset: 0x0030D258
		public SPSiteCacheClearJobDefinition()
		{
		}

		// Token: 0x060067F5 RID: 26613 RVA: 0x0030F060 File Offset: 0x0030D260
		public SPSiteCacheClearJobDefinition(SPWebApplication webapp)
			: base("job-sitelookup-clear", webapp, null, SPJobLockType.None)
		{
		}

		// Token: 0x060067F6 RID: 26614 RVA: 0x0030F070 File Offset: 0x0030D270
		public override void Execute(Guid targetInstanceId)
		{
			SPSiteCache.ClearAllLookupCaches();
		}

		// Token: 0x04003DA6 RID: 15782
		internal const string DefaultName = "job-sitelookup-clear";
	}
}
