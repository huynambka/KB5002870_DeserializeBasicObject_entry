using System.Security.Permissions;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal interface ISubscriptionProperties
{
	EntityEventType EventType { get; }

	string EntityName { get; }

	string EntityNamespace { get; }

	string LobSystemInstanceName { get; }

	string CallbackDeliveryAddress { get; }

	string ForwarderType { get; }

	string NotificationContext { get; }

	string ExternalSubscriptionId { get; }
}
