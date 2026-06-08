using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200310B RID: 12555
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.26.0")]
	internal class AddABSSupportAddDeleteTable : SPContentDatabaseAction
	{
		// Token: 0x17009BD5 RID: 39893
		// (get) Token: 0x0601E4C4 RID: 124100 RVA: 0x00A78C7D File Offset: 0x00A76E7D
		public override string Description
		{
			get
			{
				return "Add DeletedABSBlob table ";
			}
		}

		// Token: 0x17009BD6 RID: 39894
		// (get) Token: 0x0601E4C5 RID: 124101 RVA: 0x00A78C84 File Offset: 0x00A76E84
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddDeletedABSBlobTable();
			}
		}
	}
}
