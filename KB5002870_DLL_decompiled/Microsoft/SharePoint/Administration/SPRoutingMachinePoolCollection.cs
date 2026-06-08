using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("97803FE9-D1EE-4634-9A35-8A25D2728907")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPRoutingMachinePoolCollection : SPPersistedChildCollection<SPRoutingMachinePool>
{
	public SPRoutingMachinePoolCollection(SPRequestManagementSettings parent)
		: base((SPPersistedObject)parent)
	{
	}
}
