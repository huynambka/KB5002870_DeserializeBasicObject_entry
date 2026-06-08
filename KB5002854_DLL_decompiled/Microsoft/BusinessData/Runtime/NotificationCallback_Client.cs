using System;
using Microsoft.SharePoint.BusinessData;
using Microsoft.SharePoint.Client;

namespace Microsoft.BusinessData.Runtime;

[ClientCallableMetadataType(ServerTypeId = "87D0A4EE-8341-4848-8078-5135A1357A9D", Name = "NotificationCallback", MetadataTypeFor = typeof(NotificationCallback), FactoryType = typeof(BCSObjectFactory), ObjectIdentityPropertyName = "Microsoft.SharePoint.BusinessData.BCSObjectFactory.GetNotificationCallbackCanonicalId", ScriptClientNamespace = "SP.BusinessData.Runtime")]
internal sealed class NotificationCallback_Client
{
	[ClientCallableProperty(SetProperty = false)]
	internal string NotificationEndpoint { get; private set; }

	[ClientCallable]
	internal string NotificationContext { get; set; }

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	internal string NotificationForwarderType { get; set; }

	[ClientCallable]
	internal NotificationCallback_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string notificationEndpoint)
	{
		if (string.IsNullOrEmpty(notificationEndpoint))
		{
			throw new ArgumentNullException("notificationEndpoint");
		}
		NotificationEndpoint = notificationEndpoint;
		NotificationForwarderType = BuiltInNotificationForwarderTypes.Default;
	}
}
