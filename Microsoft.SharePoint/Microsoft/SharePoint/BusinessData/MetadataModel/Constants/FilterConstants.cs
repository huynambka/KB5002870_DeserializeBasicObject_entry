using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Constants
{
	// Token: 0x02003666 RID: 13926
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class FilterConstants
	{
		// Token: 0x0401A651 RID: 108113
		public const string AnchorPropertyName = "LastChangeSeen";
	}
}
