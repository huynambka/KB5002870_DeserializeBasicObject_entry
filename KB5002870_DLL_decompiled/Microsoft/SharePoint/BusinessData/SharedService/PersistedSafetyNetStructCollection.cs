using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class PersistedSafetyNetStructCollection : SPPersistedChildCollection<PersistedSafetyNetStruct>
{
	internal PersistedSafetyNetStructCollection(PersistedLoadControllerThrottleData parent)
		: base((SPPersistedObject)parent)
	{
	}
}
