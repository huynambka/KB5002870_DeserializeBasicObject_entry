using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F43 RID: 8003
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class SPProxyOperation
	{
		// Token: 0x06013CEF RID: 81135
		public abstract object Execute(SPProxyOperationArgs args);
	}
}
