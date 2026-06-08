using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200334A RID: 13130
	[Guid("4868d461-1977-4c60-b0a6-8bb7670833cf")]
	[Phase(0)]
	[TargetSchemaVersion("16.0.25.0")]
	[BackwardsCompatibleSchemaVersion("4.0.0.0")]
	[ActionBaseType(typeof(SPSearchDatabaseAction))]
	[TargetUpgradableObject(typeof(SPContentDatabase))]
	[ContentDatabaseExtension(typeof(SPSearchDatabaseExtension))]
	internal sealed class SPSearchDatabaseSequence : SPContentDatabaseExtensionUpgradeSequence, ISchemaVersioned
	{
		// Token: 0x17009F22 RID: 40738
		// (get) Token: 0x0601ECEC RID: 126188 RVA: 0x00A9B8C1 File Offset: 0x00A99AC1
		protected override Type ExtensionType
		{
			get
			{
				return typeof(SPSearchDatabaseExtension);
			}
		}

		// Token: 0x17009F23 RID: 40739
		// (get) Token: 0x0601ECED RID: 126189 RVA: 0x00A9B8CD File Offset: 0x00A99ACD
		internal override SqlSchema BaseSqlSchema
		{
			get
			{
				return (SqlSchema)SPSearchDatabaseSchema.Schema15.Copy();
			}
		}

		// Token: 0x17009F24 RID: 40740
		// (get) Token: 0x0601ECEE RID: 126190 RVA: 0x00A9B8DE File Offset: 0x00A99ADE
		internal override SqlSchema UpgradedSqlSchema
		{
			get
			{
				return SPSearchDatabaseSchema.SchemaUpgraded;
			}
		}
	}
}
