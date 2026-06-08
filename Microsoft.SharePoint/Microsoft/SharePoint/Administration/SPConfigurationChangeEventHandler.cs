using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008A3 RID: 2211
	// (Invoke) Token: 0x06005B2F RID: 23343
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public delegate void SPConfigurationChangeEventHandler(object sender, SPConfigurationChangeEventArgs e);
}
