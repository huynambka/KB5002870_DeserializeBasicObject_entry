using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001042 RID: 4162
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPExternalApplicationRequestResult
	{
		// Token: 0x0600A8DD RID: 43229
		public abstract Control GetContentControl(string initParameters);

		// Token: 0x17003343 RID: 13123
		// (get) Token: 0x0600A8DE RID: 43230
		public abstract byte[] ClientHash { get; }
	}
}
