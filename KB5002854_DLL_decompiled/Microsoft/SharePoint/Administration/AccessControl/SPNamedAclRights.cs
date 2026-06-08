using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AccessControl;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPNamedAclRights<TRightsEnum> : SPNamedObjectRights where TRightsEnum : struct
{
	public SPNamedAclRights(string name, TRightsEnum rights)
		: base(name, new SPAclRights<TRightsEnum>(rights))
	{
	}

	internal SPNamedAclRights(SPStandardRightsName name, TRightsEnum rights)
		: base(name, new SPAclRights<TRightsEnum>(rights))
	{
	}
}
