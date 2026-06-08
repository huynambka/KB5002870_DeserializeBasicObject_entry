using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPApplicationPoolCollection : SPPersistedChildCollection<SPApplicationPool>
{
	internal SPApplicationPoolCollection(SPWebService service)
		: base((SPPersistedObject)service)
	{
	}
}
