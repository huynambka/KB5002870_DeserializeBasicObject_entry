using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001D6F RID: 7535
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public sealed class AppPackageDuplicateComponentException : SPException
	{
		// Token: 0x06012A34 RID: 76340 RVA: 0x00724621 File Offset: 0x00722821
		public AppPackageDuplicateComponentException(string message)
			: base(message)
		{
		}
	}
}
