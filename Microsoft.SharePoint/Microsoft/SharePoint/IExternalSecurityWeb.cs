using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020011C9 RID: 4553
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface IExternalSecurityWeb
	{
		// Token: 0x0600B61A RID: 46618
		void Init(SPSite spSite, SPWeb spWeb);

		// Token: 0x0600B61B RID: 46619
		string GetPermission();

		// Token: 0x0600B61C RID: 46620
		DateTime GetLastModified();

		// Token: 0x0600B61D RID: 46621
		bool GetAnonymousState();

		// Token: 0x0600B61E RID: 46622
		ExternalSecurityWebProperty[] GetProperties();
	}
}
