using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("1A9E359C-3E7D-4305-A515-FF5516D2796D")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPIisWebServiceEndpointCollection : SPPersistedChildCollection<SPIisWebServiceEndpoint>
{
	internal SPIisWebServiceEndpointCollection(SPIisWebServiceApplication serviceApplication)
		: base((SPPersistedObject)serviceApplication)
	{
	}
}
