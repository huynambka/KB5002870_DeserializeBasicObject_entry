using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AccessControl;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPNamedIisWebServiceApplicationRights : SPNamedAclRights<SPIisWebServiceApplicationRights>
{
	public static readonly SPNamedIisWebServiceApplicationRights FullControl = new SPNamedIisWebServiceApplicationRights(SPStandardRightsName.FullControl, SPIisWebServiceApplicationRights.FullControl);

	public static readonly SPNamedIisWebServiceApplicationRights Read = new SPNamedIisWebServiceApplicationRights(SPStandardRightsName.Read, SPIisWebServiceApplicationRights.Read);

	public SPNamedIisWebServiceApplicationRights(string name, SPIisWebServiceApplicationRights accessRights)
		: base(name, accessRights)
	{
	}

	private SPNamedIisWebServiceApplicationRights(SPStandardRightsName name, SPIisWebServiceApplicationRights accessRights)
		: base(name, accessRights)
	{
	}
}
