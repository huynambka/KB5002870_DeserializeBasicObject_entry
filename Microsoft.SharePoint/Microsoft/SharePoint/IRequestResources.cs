using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020011C5 RID: 4549
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface IRequestResources
	{
		// Token: 0x170036D0 RID: 14032
		// (get) Token: 0x0600B616 RID: 46614
		RequestResources RequestResources { get; }

		// Token: 0x170036D1 RID: 14033
		// (get) Token: 0x0600B617 RID: 46615
		Guid RequestViewGuid { get; }
	}
}
