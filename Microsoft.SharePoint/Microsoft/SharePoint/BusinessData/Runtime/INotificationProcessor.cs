using System;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x020013B7 RID: 5047
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal interface INotificationProcessor
	{
		// Token: 0x0600C9D4 RID: 51668
		NotificationProcessorResult ProcessNotification(ISubscriptionProperties subscription, Stream inputStream);
	}
}
