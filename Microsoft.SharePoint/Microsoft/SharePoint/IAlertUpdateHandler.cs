using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020013B4 RID: 5044
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface IAlertUpdateHandler
	{
		// Token: 0x0600C9CC RID: 51660
		bool PreUpdate(SPAlert a, SPWeb web, bool newAlert, string properties);

		// Token: 0x0600C9CD RID: 51661
		bool PostUpdate(SPAlert a, SPWeb web, bool newAlert, string properties);
	}
}
