using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02000D2B RID: 3371
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public interface IAlertNotifyHandler
	{
		// Token: 0x06008FB2 RID: 36786
		bool OnNotification(SPAlertHandlerParams ahp);
	}
}
