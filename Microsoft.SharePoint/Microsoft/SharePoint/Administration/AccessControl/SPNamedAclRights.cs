using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AccessControl
{
	// Token: 0x0200078E RID: 1934
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPNamedAclRights<TRightsEnum> : SPNamedObjectRights where TRightsEnum : struct
	{
		// Token: 0x06004B51 RID: 19281 RVA: 0x0024B6F1 File Offset: 0x002498F1
		public SPNamedAclRights(string name, TRightsEnum rights)
			: base(name, new SPAclRights<TRightsEnum>(rights))
		{
		}

		// Token: 0x06004B52 RID: 19282 RVA: 0x0024B700 File Offset: 0x00249900
		internal SPNamedAclRights(SPStandardRightsName name, TRightsEnum rights)
			: base(name, new SPAclRights<TRightsEnum>(rights))
		{
		}
	}
}
