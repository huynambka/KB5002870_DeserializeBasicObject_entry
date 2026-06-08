using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AAD RID: 2733
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("C726A96C-AF39-4254-B774-D9C7F7276758")]
	internal class SPRepairSiteJobDefinition : SPContentDatabaseJobDefinition
	{
		// Token: 0x060073FE RID: 29694 RVA: 0x00356DDD File Offset: 0x00354FDD
		public SPRepairSiteJobDefinition()
		{
		}

		// Token: 0x060073FF RID: 29695 RVA: 0x00356DE5 File Offset: 0x00354FE5
		public SPRepairSiteJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x17002198 RID: 8600
		// (get) Token: 0x06007400 RID: 29696 RVA: 0x00356DEF File Offset: 0x00354FEF
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleRepairSite", new object[0]);
			}
		}

		// Token: 0x06007401 RID: 29697 RVA: 0x00356E01 File Offset: 0x00355001
		public override void Execute(SPContentDatabase db, SPJobState jobState)
		{
			if (db.IsReadOnly || db.SkipOrphanCheck || jobState.ShouldStop)
			{
				return;
			}
			db.RepairSiteOrphans(true, false, false);
		}

		// Token: 0x17002199 RID: 8601
		// (get) Token: 0x06007402 RID: 29698 RVA: 0x00356E26 File Offset: 0x00355026
		public override bool EnableBackup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04004325 RID: 17189
		internal const string DefaultName = "job-repair-site";
	}
}
