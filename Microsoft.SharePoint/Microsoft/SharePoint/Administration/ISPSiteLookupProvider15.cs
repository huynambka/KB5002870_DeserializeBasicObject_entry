using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200064A RID: 1610
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public interface ISPSiteLookupProvider15
	{
		// Token: 0x06003FD1 RID: 16337
		int AddSite(SPSiteLookupInfo info, bool resyncMode);
	}
}
