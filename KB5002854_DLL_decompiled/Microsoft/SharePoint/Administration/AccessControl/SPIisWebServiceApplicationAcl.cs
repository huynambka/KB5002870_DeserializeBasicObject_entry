using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AccessControl;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPIisWebServiceApplicationAcl : SPAcl<SPIisWebServiceApplicationRights>
{
	internal SPIisWebServiceApplicationAcl()
	{
	}

	internal SPIisWebServiceApplicationAcl(string persistedAcl)
		: base(persistedAcl)
	{
	}
}
