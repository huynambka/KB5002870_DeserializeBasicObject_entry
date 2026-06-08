using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x0200374C RID: 14156
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class PersistedSafetyNetStructCollection : SPPersistedChildCollection<PersistedSafetyNetStruct>
	{
		// Token: 0x06020BFE RID: 134142 RVA: 0x00B5B311 File Offset: 0x00B59511
		internal PersistedSafetyNetStructCollection(PersistedLoadControllerThrottleData parent)
			: base(parent)
		{
		}
	}
}
