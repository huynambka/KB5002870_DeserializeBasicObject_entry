using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AccessControl
{
	// Token: 0x02000790 RID: 1936
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPCentralAdministrationSecurity : SPAclSecurity<SPCentralAdministrationRights>
	{
		// Token: 0x06004B56 RID: 19286 RVA: 0x0024B74E File Offset: 0x0024994E
		internal SPCentralAdministrationSecurity(SPNamedAclRights<SPCentralAdministrationRights>[] namedObjectRights, SPCentralAdministrationAcl acl)
			: base(namedObjectRights, acl)
		{
		}

		// Token: 0x170014AF RID: 5295
		// (get) Token: 0x06004B57 RID: 19287 RVA: 0x0024B758 File Offset: 0x00249958
		internal override SPSecuritySubjectType SubjectType
		{
			get
			{
				return SPSecuritySubjectType.Unspecified;
			}
		}
	}
}
