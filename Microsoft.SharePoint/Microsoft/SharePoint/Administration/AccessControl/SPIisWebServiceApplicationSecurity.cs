using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AccessControl
{
	// Token: 0x02000B3E RID: 2878
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPIisWebServiceApplicationSecurity : SPAclSecurity<SPIisWebServiceApplicationRights>
	{
		// Token: 0x06007B3D RID: 31549 RVA: 0x0038B0E8 File Offset: 0x003892E8
		internal SPIisWebServiceApplicationSecurity(SPNamedAclRights<SPIisWebServiceApplicationRights>[] namedObjectRights, SPIisWebServiceApplicationAcl acl)
			: base(namedObjectRights, acl)
		{
		}

		// Token: 0x170023D9 RID: 9177
		// (get) Token: 0x06007B3E RID: 31550 RVA: 0x0038B0F2 File Offset: 0x003892F2
		internal override SPSecuritySubjectType SubjectType
		{
			get
			{
				return SPSecuritySubjectType.Claims;
			}
		}
	}
}
