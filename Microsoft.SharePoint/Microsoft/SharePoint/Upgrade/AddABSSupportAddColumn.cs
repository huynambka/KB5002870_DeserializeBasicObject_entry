using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003108 RID: 12552
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.23.0")]
	internal class AddABSSupportAddColumn : SPContentDatabaseAction
	{
		// Token: 0x17009BCF RID: 39887
		// (get) Token: 0x0601E4BB RID: 124091 RVA: 0x00A78C3B File Offset: 0x00A76E3B
		public override string Description
		{
			get
			{
				return "Add ABS support for Docstreams table, Add Column. ";
			}
		}

		// Token: 0x17009BD0 RID: 39888
		// (get) Token: 0x0601E4BC RID: 124092 RVA: 0x00A78C42 File Offset: 0x00A76E42
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddABSSupportForDocStreamsAddColumn();
			}
		}
	}
}
