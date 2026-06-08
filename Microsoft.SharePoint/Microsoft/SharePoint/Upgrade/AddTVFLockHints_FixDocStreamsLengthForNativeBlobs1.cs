using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030FB RID: 12539
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.9.0")]
	internal class AddTVFLockHints_FixDocStreamsLengthForNativeBlobs1 : SPContentDatabaseAction
	{
		// Token: 0x17009BB5 RID: 39861
		// (get) Token: 0x0601E494 RID: 124052 RVA: 0x00A78B1D File Offset: 0x00A76D1D
		public override string Description
		{
			get
			{
				return "Add TVF LockHints.";
			}
		}

		// Token: 0x17009BB6 RID: 39862
		// (get) Token: 0x0601E495 RID: 124053 RVA: 0x00A78B24 File Offset: 0x00A76D24
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddTVF_AllDocVersions_ALL();
			}
		}
	}
}
