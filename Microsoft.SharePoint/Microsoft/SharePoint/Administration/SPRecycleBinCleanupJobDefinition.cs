using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AC6 RID: 2758
	[Guid("22566F45-F0C6-452e-892C-BB9B186C8AA6")]
	internal class SPRecycleBinCleanupJobDefinition : SPNativeDatabaseJobDefinition
	{
		// Token: 0x060074A9 RID: 29865 RVA: 0x0035A527 File Offset: 0x00358727
		public SPRecycleBinCleanupJobDefinition()
		{
		}

		// Token: 0x060074AA RID: 29866 RVA: 0x0035A52F File Offset: 0x0035872F
		public SPRecycleBinCleanupJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x170021CE RID: 8654
		// (get) Token: 0x060074AB RID: 29867 RVA: 0x0035A539 File Offset: 0x00358739
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleRecycleBin", new object[0]);
			}
		}

		// Token: 0x170021CF RID: 8655
		// (get) Token: 0x060074AC RID: 29868 RVA: 0x0035A54B File Offset: 0x0035874B
		internal override SPJobTypeNative JobType
		{
			get
			{
				return SPJobTypeNative.RecycleBinCleanup;
			}
		}

		// Token: 0x170021D0 RID: 8656
		// (get) Token: 0x060074AD RID: 29869 RVA: 0x0035A54E File Offset: 0x0035874E
		public override bool EnableBackup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0400435D RID: 17245
		internal const string DefaultName = "job-recycle-bin-cleanup";
	}
}
