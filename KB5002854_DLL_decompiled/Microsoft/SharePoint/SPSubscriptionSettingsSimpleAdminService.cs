using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal abstract class SPSubscriptionSettingsSimpleAdminService : SPPersistedObject
{
	protected SPSubscriptionSettingsSimpleAdminService()
	{
	}

	protected SPSubscriptionSettingsSimpleAdminService(string name, SPPersistedObject owner)
		: base(name, owner)
	{
	}

	public abstract SPSubscriptionSettingsPropertySetResult GetSubscriptionPropertySet(Guid subscriptionId, Guid typeId);
}
