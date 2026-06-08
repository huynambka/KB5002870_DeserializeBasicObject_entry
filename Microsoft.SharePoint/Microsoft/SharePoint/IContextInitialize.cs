using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020011C6 RID: 4550
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface IContextInitialize
	{
		// Token: 0x0600B618 RID: 46616
		void OnPreContextInitialized(SPWeb web);
	}
}
