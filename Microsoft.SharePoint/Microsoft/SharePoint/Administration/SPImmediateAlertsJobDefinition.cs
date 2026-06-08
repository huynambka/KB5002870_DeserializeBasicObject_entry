using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AC2 RID: 2754
	[Guid("2CEB49D6-9C62-4357-BD1A-B0F7B860D354")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPImmediateAlertsJobDefinition : SPNativeDatabaseJobDefinition
	{
		// Token: 0x06007495 RID: 29845 RVA: 0x0035A468 File Offset: 0x00358668
		public SPImmediateAlertsJobDefinition()
		{
		}

		// Token: 0x06007496 RID: 29846 RVA: 0x0035A470 File Offset: 0x00358670
		public SPImmediateAlertsJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x170021C1 RID: 8641
		// (get) Token: 0x06007497 RID: 29847 RVA: 0x0035A47A File Offset: 0x0035867A
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleImmediateAlerts", new object[0]);
			}
		}

		// Token: 0x170021C2 RID: 8642
		// (get) Token: 0x06007498 RID: 29848 RVA: 0x0035A48C File Offset: 0x0035868C
		internal override SPJobTypeNative JobType
		{
			get
			{
				return SPJobTypeNative.Min;
			}
		}

		// Token: 0x170021C3 RID: 8643
		// (get) Token: 0x06007499 RID: 29849 RVA: 0x0035A48F File Offset: 0x0035868F
		public override bool EnableBackup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170021C4 RID: 8644
		// (get) Token: 0x0600749A RID: 29850 RVA: 0x0035A492 File Offset: 0x00358692
		public override string Description
		{
			get
			{
				return SPResource.GetString("TimerJobTitleImmediateDescription", new object[0]);
			}
		}

		// Token: 0x04004359 RID: 17241
		internal const string DefaultName = "job-immediate-alerts";
	}
}
