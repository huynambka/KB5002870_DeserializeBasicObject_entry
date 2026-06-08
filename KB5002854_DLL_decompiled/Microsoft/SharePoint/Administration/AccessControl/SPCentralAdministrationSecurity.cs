using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AccessControl;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPCentralAdministrationSecurity : SPAclSecurity<SPCentralAdministrationRights>
{
	internal override SPSecuritySubjectType SubjectType => SPSecuritySubjectType.Unspecified;

	internal SPCentralAdministrationSecurity(SPNamedAclRights<SPCentralAdministrationRights>[] namedObjectRights, SPCentralAdministrationAcl acl)
		: base(namedObjectRights, (SPAcl<SPCentralAdministrationRights>)acl)
	{
	}
}
