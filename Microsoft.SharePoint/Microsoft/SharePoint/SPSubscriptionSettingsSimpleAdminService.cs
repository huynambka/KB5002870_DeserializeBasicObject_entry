using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001F1F RID: 7967
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal abstract class SPSubscriptionSettingsSimpleAdminService : SPPersistedObject
	{
		// Token: 0x06013C06 RID: 80902 RVA: 0x007A99B1 File Offset: 0x007A7BB1
		protected SPSubscriptionSettingsSimpleAdminService()
		{
		}

		// Token: 0x06013C07 RID: 80903 RVA: 0x007A99B9 File Offset: 0x007A7BB9
		protected SPSubscriptionSettingsSimpleAdminService(string name, SPPersistedObject owner)
			: base(name, owner)
		{
		}

		// Token: 0x06013C08 RID: 80904
		public abstract SPSubscriptionSettingsPropertySetResult GetSubscriptionPropertySet(Guid subscriptionId, Guid typeId);
	}
}
