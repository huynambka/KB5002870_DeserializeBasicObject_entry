using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AC3 RID: 2755
	[Obsolete("Deprecated object. Do not use except for upgrade scenarios.", false)]
	[Guid("7B0881F1-8D31-4807-8615-F5BCF9894253")]
	internal class SPUsageAnalysisJobDefinition : SPNativeJobDefinition
	{
		// Token: 0x170021C5 RID: 8645
		// (get) Token: 0x0600749C RID: 29852 RVA: 0x0035A4AC File Offset: 0x003586AC
		internal override SPJobTypeNative JobType
		{
			get
			{
				return SPJobTypeNative.Nil;
			}
		}

		// Token: 0x170021C6 RID: 8646
		// (get) Token: 0x0600749D RID: 29853 RVA: 0x0035A4AF File Offset: 0x003586AF
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPUsageAnalysisJobDefinitionDescription", new object[0]);
			}
		}

		// Token: 0x0400435A RID: 17242
		internal const string DefaultName = "job-usage-analysis";
	}
}
