using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003332 RID: 13106
	[Guid("d40b0ae0-1511-42d3-a1d3-f2d6dfcfe4d7")]
	[TargetSchemaVersion("16.0.6.0")]
	[BackwardsCompatibleSchemaVersion("15.0.27.0")]
	[ActionBaseType(typeof(AppManagementServiceDatabaseAction))]
	[TargetUpgradableObject(typeof(AppManagementServiceDatabase))]
	[Phase(0)]
	internal sealed class AppManagementServiceDatabaseSequence : SPDatabaseWssSequence
	{
		// Token: 0x17009ED8 RID: 40664
		// (get) Token: 0x0601EC54 RID: 126036 RVA: 0x00A98C60 File Offset: 0x00A96E60
		internal override SqlSchema BaseSqlSchema
		{
			get
			{
				return (SqlSchema)SPAppManagementSqlSchema.Schema15.Copy();
			}
		}

		// Token: 0x17009ED9 RID: 40665
		// (get) Token: 0x0601EC55 RID: 126037 RVA: 0x00A98C71 File Offset: 0x00A96E71
		internal override SqlSchema UpgradedSqlSchema
		{
			get
			{
				return SPAppManagementSqlSchema.SchemaUpgraded;
			}
		}
	}
}
