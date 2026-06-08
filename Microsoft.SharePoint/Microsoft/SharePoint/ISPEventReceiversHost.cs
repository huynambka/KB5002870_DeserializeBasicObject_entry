using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001383 RID: 4995
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface ISPEventReceiversHost
	{
		// Token: 0x17003C7E RID: 15486
		// (get) Token: 0x0600C7F1 RID: 51185
		Guid GetReceiverHostId { get; }

		// Token: 0x0600C7F2 RID: 51186
		void FetchEventReceivers(out int count, out object variantEventReceivers);

		// Token: 0x0600C7F3 RID: 51187
		void AddEventReceiverCallback(SPEventReceiverDefinition eventReceiverDefinition, SPList contextList);

		// Token: 0x0600C7F4 RID: 51188
		void DirtyEventReceivers();
	}
}
