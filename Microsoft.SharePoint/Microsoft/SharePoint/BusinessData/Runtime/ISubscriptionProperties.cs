using System;
using System.Security.Permissions;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x02003800 RID: 14336
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal interface ISubscriptionProperties
	{
		// Token: 0x1700A7C5 RID: 42949
		// (get) Token: 0x060211CE RID: 135630
		Microsoft.BusinessData.Runtime.EntityEventType EventType { get; }

		// Token: 0x1700A7C6 RID: 42950
		// (get) Token: 0x060211CF RID: 135631
		string EntityName { get; }

		// Token: 0x1700A7C7 RID: 42951
		// (get) Token: 0x060211D0 RID: 135632
		string EntityNamespace { get; }

		// Token: 0x1700A7C8 RID: 42952
		// (get) Token: 0x060211D1 RID: 135633
		string LobSystemInstanceName { get; }

		// Token: 0x1700A7C9 RID: 42953
		// (get) Token: 0x060211D2 RID: 135634
		string CallbackDeliveryAddress { get; }

		// Token: 0x1700A7CA RID: 42954
		// (get) Token: 0x060211D3 RID: 135635
		string ForwarderType { get; }

		// Token: 0x1700A7CB RID: 42955
		// (get) Token: 0x060211D4 RID: 135636
		string NotificationContext { get; }

		// Token: 0x1700A7CC RID: 42956
		// (get) Token: 0x060211D5 RID: 135637
		string ExternalSubscriptionId { get; }
	}
}
