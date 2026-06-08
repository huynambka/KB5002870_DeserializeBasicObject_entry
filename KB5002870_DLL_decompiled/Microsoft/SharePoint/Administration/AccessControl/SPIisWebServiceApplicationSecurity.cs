using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AccessControl;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPIisWebServiceApplicationSecurity : SPAclSecurity<SPIisWebServiceApplicationRights>
{
	internal override SPSecuritySubjectType SubjectType => SPSecuritySubjectType.Claims;

	internal SPIisWebServiceApplicationSecurity(SPNamedAclRights<SPIisWebServiceApplicationRights>[] namedObjectRights, SPIisWebServiceApplicationAcl acl)
		: base(namedObjectRights, (SPAcl<SPIisWebServiceApplicationRights>)acl)
	{
	}
}
