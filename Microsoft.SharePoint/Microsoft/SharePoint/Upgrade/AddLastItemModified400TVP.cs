using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200315D RID: 12637
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.1")]
	internal class AddLastItemModified400TVP : SPContentDatabaseAction
	{
		// Token: 0x17009C73 RID: 40051
		// (get) Token: 0x0601E5BA RID: 124346 RVA: 0x00A79A0C File Offset: 0x00A77C0C
		public override string Description
		{
			get
			{
				return "Widen last item modified TVP to support 400 characters.";
			}
		}

		// Token: 0x17009C74 RID: 40052
		// (get) Token: 0x0601E5BB RID: 124347 RVA: 0x00A79A13 File Offset: 0x00A77C13
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddLastItemModified400TVP();
			}
		}
	}
}
