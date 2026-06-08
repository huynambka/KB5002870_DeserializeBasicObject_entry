using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FAD RID: 4013
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public interface IRequiresCultureInfo
	{
		// Token: 0x170031B8 RID: 12728
		// (get) Token: 0x0600A331 RID: 41777
		bool RequiresCultureInfo { get; }
	}
}
