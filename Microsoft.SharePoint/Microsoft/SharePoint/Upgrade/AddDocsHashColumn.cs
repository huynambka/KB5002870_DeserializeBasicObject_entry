using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030F6 RID: 12534
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.4.0")]
	internal class AddDocsHashColumn : SPContentDatabaseAction
	{
		// Token: 0x17009BAB RID: 39851
		// (get) Token: 0x0601E485 RID: 124037 RVA: 0x00A78AAF File Offset: 0x00A76CAF
		public override string Description
		{
			get
			{
				return "Add Docs Hash column.";
			}
		}

		// Token: 0x17009BAC RID: 39852
		// (get) Token: 0x0601E486 RID: 124038 RVA: 0x00A78AB6 File Offset: 0x00A76CB6
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddDocsHash();
			}
		}
	}
}
