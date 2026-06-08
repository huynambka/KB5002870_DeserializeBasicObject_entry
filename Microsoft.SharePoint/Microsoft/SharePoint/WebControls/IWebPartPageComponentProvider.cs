using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023D1 RID: 9169
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public interface IWebPartPageComponentProvider
	{
		// Token: 0x17006BFC RID: 27644
		// (get) Token: 0x0601687D RID: 92285
		WebPartContextualInfo WebPartContextualInfo { get; }
	}
}
