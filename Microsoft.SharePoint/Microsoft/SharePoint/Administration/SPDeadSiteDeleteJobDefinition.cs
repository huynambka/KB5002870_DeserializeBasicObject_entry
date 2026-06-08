using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AC4 RID: 2756
	[Guid("FD47A09D-3F2F-4ec3-AD2B-A295F521F737")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SPDeadSiteDeleteJobDefinition : SPNativeDatabaseJobDefinition
	{
		// Token: 0x0600749E RID: 29854 RVA: 0x0035A4C1 File Offset: 0x003586C1
		public SPDeadSiteDeleteJobDefinition()
		{
		}

		// Token: 0x0600749F RID: 29855 RVA: 0x0035A4C9 File Offset: 0x003586C9
		public SPDeadSiteDeleteJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x170021C7 RID: 8647
		// (get) Token: 0x060074A0 RID: 29856 RVA: 0x0035A4D3 File Offset: 0x003586D3
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleDeadSiteDelete", new object[0]);
			}
		}

		// Token: 0x170021C8 RID: 8648
		// (get) Token: 0x060074A1 RID: 29857 RVA: 0x0035A4E5 File Offset: 0x003586E5
		internal override SPJobTypeNative JobType
		{
			get
			{
				return SPJobTypeNative.DeadSiteDelete;
			}
		}

		// Token: 0x170021C9 RID: 8649
		// (get) Token: 0x060074A2 RID: 29858 RVA: 0x0035A4E8 File Offset: 0x003586E8
		public override bool EnableBackup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0400435B RID: 17243
		internal const string DefaultName = "job-dead-site-delete";
	}
}
