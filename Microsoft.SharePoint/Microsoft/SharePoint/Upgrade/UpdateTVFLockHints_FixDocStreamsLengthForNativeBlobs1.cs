using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030FA RID: 12538
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.8.0")]
	internal class UpdateTVFLockHints_FixDocStreamsLengthForNativeBlobs1 : SPContentDatabaseAction
	{
		// Token: 0x17009BB3 RID: 39859
		// (get) Token: 0x0601E491 RID: 124049 RVA: 0x00A78B07 File Offset: 0x00A76D07
		public override string Description
		{
			get
			{
				return "Update TVF LockHints.";
			}
		}

		// Token: 0x17009BB4 RID: 39860
		// (get) Token: 0x0601E492 RID: 124050 RVA: 0x00A78B0E File Offset: 0x00A76D0E
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.UpdateTVF_AllDocs_ALL();
			}
		}
	}
}
