using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("4A835050-85FC-4716-ACC1-8C2FCA63D667")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPIisWebServiceApplicationPoolCollection : SPPersistedChildCollection<SPIisWebServiceApplicationPool>
{
	internal SPIisWebServiceApplicationPoolCollection(SPIisWebServiceSettings parent)
		: base((SPPersistedObject)parent)
	{
	}
}
