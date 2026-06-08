using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("b70a1bdd-14ba-4a62-bcd7-afb1b342605b")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPServiceDsnObjectProviderCollection : SPPersistedTypeCollection<SPServiceDsnObjectProvider>
{
	public SPServiceDsnObjectProviderCollection(SPFarm farm)
		: base(farm)
	{
	}
}
