using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B41 RID: 2881
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface IServiceEndpoint
	{
		// Token: 0x170023E0 RID: 9184
		// (get) Token: 0x06007B56 RID: 31574
		Uri Uri { get; }

		// Token: 0x170023E1 RID: 9185
		// (get) Token: 0x06007B57 RID: 31575
		IEnumerable<Uri> ListenUris { get; }
	}
}
