using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031A5 RID: 12709
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.143.0")]
	internal class AddDocStreamsContentTVPForCompression : SPContentDatabaseAction
	{
		// Token: 0x17009D03 RID: 40195
		// (get) Token: 0x0601E692 RID: 124562 RVA: 0x00A7A03C File Offset: 0x00A7823C
		public override string Description
		{
			get
			{
				return "Add a TVP to make updating docstream rows with compression blobs.";
			}
		}

		// Token: 0x17009D04 RID: 40196
		// (get) Token: 0x0601E693 RID: 124563 RVA: 0x00A7A043 File Offset: 0x00A78243
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddDocStreamsContentTVPForCompression();
			}
		}
	}
}
