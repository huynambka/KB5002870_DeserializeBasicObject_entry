using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AccessControl
{
	// Token: 0x02000B3D RID: 2877
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPNamedIisWebServiceApplicationRights : SPNamedAclRights<SPIisWebServiceApplicationRights>
	{
		// Token: 0x06007B3A RID: 31546 RVA: 0x0038B0A9 File Offset: 0x003892A9
		public SPNamedIisWebServiceApplicationRights(string name, SPIisWebServiceApplicationRights accessRights)
			: base(name, accessRights)
		{
		}

		// Token: 0x06007B3B RID: 31547 RVA: 0x0038B0B3 File Offset: 0x003892B3
		private SPNamedIisWebServiceApplicationRights(SPStandardRightsName name, SPIisWebServiceApplicationRights accessRights)
			: base(name, accessRights)
		{
		}

		// Token: 0x04004591 RID: 17809
		public static readonly SPNamedIisWebServiceApplicationRights FullControl = new SPNamedIisWebServiceApplicationRights(SPStandardRightsName.FullControl, SPIisWebServiceApplicationRights.FullControl);

		// Token: 0x04004592 RID: 17810
		public static readonly SPNamedIisWebServiceApplicationRights Read = new SPNamedIisWebServiceApplicationRights(SPStandardRightsName.Read, SPIisWebServiceApplicationRights.Read);
	}
}
