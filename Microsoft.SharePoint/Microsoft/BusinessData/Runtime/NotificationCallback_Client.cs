using System;
using Microsoft.SharePoint.BusinessData;
using Microsoft.SharePoint.Client;

namespace Microsoft.BusinessData.Runtime
{
	// Token: 0x02003712 RID: 14098
	[ClientCallableMetadataType(ServerTypeId = "87D0A4EE-8341-4848-8078-5135A1357A9D", Name = "NotificationCallback", MetadataTypeFor = typeof(NotificationCallback), FactoryType = typeof(BCSObjectFactory), ObjectIdentityPropertyName = "Microsoft.SharePoint.BusinessData.BCSObjectFactory.GetNotificationCallbackCanonicalId", ScriptClientNamespace = "SP.BusinessData.Runtime")]
	internal sealed class NotificationCallback_Client
	{
		// Token: 0x060209D4 RID: 133588 RVA: 0x00B53F54 File Offset: 0x00B52154
		[ClientCallable]
		internal NotificationCallback_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string notificationEndpoint)
		{
			if (string.IsNullOrEmpty(notificationEndpoint))
			{
				throw new ArgumentNullException("notificationEndpoint");
			}
			this.NotificationEndpoint = notificationEndpoint;
			this.NotificationForwarderType = BuiltInNotificationForwarderTypes.Default;
		}

		// Token: 0x1700A62C RID: 42540
		// (get) Token: 0x060209D5 RID: 133589 RVA: 0x00B53F81 File Offset: 0x00B52181
		// (set) Token: 0x060209D6 RID: 133590 RVA: 0x00B53F89 File Offset: 0x00B52189
		[ClientCallableProperty(SetProperty = false)]
		internal string NotificationEndpoint { get; private set; }

		// Token: 0x1700A62D RID: 42541
		// (get) Token: 0x060209D7 RID: 133591 RVA: 0x00B53F92 File Offset: 0x00B52192
		// (set) Token: 0x060209D8 RID: 133592 RVA: 0x00B53F9A File Offset: 0x00B5219A
		[ClientCallable]
		internal string NotificationContext { get; set; }

		// Token: 0x1700A62E RID: 42542
		// (get) Token: 0x060209D9 RID: 133593 RVA: 0x00B53FA3 File Offset: 0x00B521A3
		// (set) Token: 0x060209DA RID: 133594 RVA: 0x00B53FAB File Offset: 0x00B521AB
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
		internal string NotificationForwarderType { get; set; }
	}
}
