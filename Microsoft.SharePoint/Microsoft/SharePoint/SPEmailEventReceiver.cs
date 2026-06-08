using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200136C RID: 4972
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPEmailEventReceiver
	{
		// Token: 0x0600C69F RID: 50847 RVA: 0x004FE3E2 File Offset: 0x004FC5E2
		public virtual void EmailReceived(SPList list, SPEmailMessage emailMessage, string receiverData)
		{
		}
	}
}
