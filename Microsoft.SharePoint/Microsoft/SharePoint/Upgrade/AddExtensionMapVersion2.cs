using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030E9 RID: 12521
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.5.0")]
	internal class AddExtensionMapVersion2 : SPConfigurationDatabaseAction
	{
		// Token: 0x17009B96 RID: 39830
		// (get) Token: 0x0601E460 RID: 124000 RVA: 0x00A788BE File Offset: 0x00A76ABE
		public override string Description
		{
			get
			{
				return "Add a version column to extension map";
			}
		}

		// Token: 0x17009B97 RID: 39831
		// (get) Token: 0x0601E461 RID: 124001 RVA: 0x00A788C5 File Offset: 0x00A76AC5
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPConfigDBSqlSchemaUpgradeActions.AddVersionColumn();
			}
		}
	}
}
