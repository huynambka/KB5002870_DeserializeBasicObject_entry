using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AC0 RID: 2752
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal abstract class SPNativeJobDefinition : SPJobDefinition
	{
		// Token: 0x0600748E RID: 29838 RVA: 0x0035A344 File Offset: 0x00358544
		public SPNativeJobDefinition()
		{
		}

		// Token: 0x0600748F RID: 29839 RVA: 0x0035A34C File Offset: 0x0035854C
		public SPNativeJobDefinition(string name, SPWebApplication webApplication, SPServer server, SPJobLockType lockType)
			: base(name, webApplication, server, lockType)
		{
		}

		// Token: 0x170021C0 RID: 8640
		// (get) Token: 0x06007490 RID: 29840
		internal abstract SPJobTypeNative JobType { get; }

		// Token: 0x06007491 RID: 29841 RVA: 0x0035A35C File Offset: 0x0035855C
		public override void Execute(Guid targetInstanceId)
		{
			using (SPRequest request = SPFarm.Request)
			{
				request.DispatchTimerJob((int)this.JobType, base.WebApplication.Id, (int)base.LockType, Guid.Empty, null, null, null, null);
			}
		}
	}
}
