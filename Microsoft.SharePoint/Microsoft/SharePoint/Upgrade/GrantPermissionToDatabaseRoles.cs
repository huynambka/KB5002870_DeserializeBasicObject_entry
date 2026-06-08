using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031EA RID: 12778
	[TargetSchemaVersion("16.0.6.0")]
	internal class GrantPermissionToDatabaseRoles : SPGlobalExtensionUpgradeAction
	{
		// Token: 0x17009D65 RID: 40293
		// (get) Token: 0x0601E77C RID: 124796 RVA: 0x00A7DA22 File Offset: 0x00A7BC22
		public override string Description
		{
			get
			{
				return "Grant permission to database roles";
			}
		}

		// Token: 0x0601E77D RID: 124797 RVA: 0x00A7DA29 File Offset: 0x00A7BC29
		public override void Upgrade()
		{
			base.ExecuteSql(string.Format(CultureInfo.InvariantCulture, SPGlobalExtensionSchema.GrantPermissionToDatabaseRolesSqlText, new object[0]));
		}
	}
}
