using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AccessControl;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPNamedCentralAdministrationRights : SPNamedAclRights<SPCentralAdministrationRights>
{
	public static readonly SPNamedCentralAdministrationRights FullControl = new SPNamedCentralAdministrationRights(SPStandardRightsName.FullControl, SPCentralAdministrationRights.FullControl);

	public static readonly SPNamedCentralAdministrationRights Read = new SPNamedCentralAdministrationRights(SPStandardRightsName.Read, SPCentralAdministrationRights.Read);

	public SPNamedCentralAdministrationRights(string name, SPCentralAdministrationRights accessRights)
		: base(name, accessRights)
	{
	}

	private SPNamedCentralAdministrationRights(SPStandardRightsName name, SPCentralAdministrationRights accessRights)
		: base(name, accessRights)
	{
	}
}
