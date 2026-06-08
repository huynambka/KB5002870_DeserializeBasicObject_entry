using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003347 RID: 13127
	[BackwardsCompatibleSchemaVersion("4.0.0.0")]
	[ActionBaseType(typeof(SPGlobalExtensionUpgradeAction))]
	[TargetUpgradableObject(typeof(SPContentDatabase))]
	[TargetSchemaVersion("16.0.8.0")]
	[Guid("51a10866-84fa-4a60-b6b4-282ff1b9372c")]
	[Phase(2)]
	internal class SPGlobalExtensionUpgradeSequence : SPContentDatabaseExtensionUpgradeSequence
	{
		// Token: 0x17009F18 RID: 40728
		// (get) Token: 0x0601ECDE RID: 126174 RVA: 0x00A9B7FD File Offset: 0x00A999FD
		internal override SqlSchema BaseSqlSchema
		{
			get
			{
				return SPGlobalExtensionSchema.BuildBaseSchema();
			}
		}

		// Token: 0x17009F19 RID: 40729
		// (get) Token: 0x0601ECDF RID: 126175 RVA: 0x00A9B804 File Offset: 0x00A99A04
		internal override SqlSchema UpgradedSqlSchema
		{
			get
			{
				return SPGlobalExtensionSchema.BuildSchemaLatest(null);
			}
		}

		// Token: 0x17009F1A RID: 40730
		// (get) Token: 0x0601ECE0 RID: 126176 RVA: 0x00A9B80C File Offset: 0x00A99A0C
		protected override Type ExtensionType
		{
			get
			{
				return typeof(SPGlobalExtension);
			}
		}
	}
}
