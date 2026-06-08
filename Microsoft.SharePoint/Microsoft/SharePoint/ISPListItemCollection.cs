using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001514 RID: 5396
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal interface ISPListItemCollection
	{
		// Token: 0x0600DC33 RID: 56371
		SPListItem ItemFactory(int index);
	}
}
