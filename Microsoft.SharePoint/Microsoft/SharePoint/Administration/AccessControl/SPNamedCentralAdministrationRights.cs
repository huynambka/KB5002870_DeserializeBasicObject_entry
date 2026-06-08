using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AccessControl
{
	// Token: 0x0200078F RID: 1935
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPNamedCentralAdministrationRights : SPNamedAclRights<SPCentralAdministrationRights>
	{
		// Token: 0x06004B53 RID: 19283 RVA: 0x0024B70F File Offset: 0x0024990F
		public SPNamedCentralAdministrationRights(string name, SPCentralAdministrationRights accessRights)
			: base(name, accessRights)
		{
		}

		// Token: 0x06004B54 RID: 19284 RVA: 0x0024B719 File Offset: 0x00249919
		private SPNamedCentralAdministrationRights(SPStandardRightsName name, SPCentralAdministrationRights accessRights)
			: base(name, accessRights)
		{
		}

		// Token: 0x04002E9B RID: 11931
		public static readonly SPNamedCentralAdministrationRights FullControl = new SPNamedCentralAdministrationRights(SPStandardRightsName.FullControl, SPCentralAdministrationRights.FullControl);

		// Token: 0x04002E9C RID: 11932
		public static readonly SPNamedCentralAdministrationRights Read = new SPNamedCentralAdministrationRights(SPStandardRightsName.Read, SPCentralAdministrationRights.Read);
	}
}
