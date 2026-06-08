using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200333A RID: 13114
	[Guid("46B326E0-8841-4541-966C-90FB1BE346BE")]
	[Phase(101)]
	[TargetSchemaVersion("16.0.2.0")]
	[BackwardsCompatibleSchemaVersion("4.0.0.0")]
	[TargetUpgradableObject(typeof(SPContentDatabase))]
	[ContentDatabaseExtension(typeof(SPAppManagementExtension))]
	[ActionBaseType(typeof(SPAppManagementExtensionUpgradeAction))]
	internal class SPAppManagementExtensionUpgradeSequence : SPContentDatabaseExtensionUpgradeSequence, ISchemaVersioned
	{
		// Token: 0x17009EF0 RID: 40688
		// (get) Token: 0x0601EC7F RID: 126079 RVA: 0x00A994F0 File Offset: 0x00A976F0
		protected override Type ExtensionType
		{
			get
			{
				return typeof(SPAppManagementExtension);
			}
		}

		// Token: 0x17009EF1 RID: 40689
		// (get) Token: 0x0601EC80 RID: 126080 RVA: 0x00A994FC File Offset: 0x00A976FC
		internal override SqlSchema BaseSqlSchema
		{
			get
			{
				return (SqlSchema)SPAppManagementDatabaseExtensionSchema.BuildBaseMinDbSchema().Copy();
			}
		}
	}
}
