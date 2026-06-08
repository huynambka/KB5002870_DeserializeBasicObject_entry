using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030FC RID: 12540
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.10.0")]
	internal class UpdateTVFLockHints_FixDocStreamsLengthForNativeBlobs3 : SPContentDatabaseAction
	{
		// Token: 0x17009BB7 RID: 39863
		// (get) Token: 0x0601E497 RID: 124055 RVA: 0x00A78B33 File Offset: 0x00A76D33
		public override string Description
		{
			get
			{
				return "Update TVF LockHints.";
			}
		}

		// Token: 0x17009BB8 RID: 39864
		// (get) Token: 0x0601E498 RID: 124056 RVA: 0x00A78B3A File Offset: 0x00A76D3A
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.UpdateTVF_DocsToStreams_SiteDocHistVerLvlPart();
			}
		}
	}
}
