using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003182 RID: 12674
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.38")]
	internal class WidenSolutionsName400 : SPContentDatabaseAction
	{
		// Token: 0x17009CBD RID: 40125
		// (get) Token: 0x0601E629 RID: 124457 RVA: 0x00A79D3A File Offset: 0x00A77F3A
		public override string Description
		{
			get
			{
				return "Widen Solutions Name to support 400 characters.";
			}
		}

		// Token: 0x17009CBE RID: 40126
		// (get) Token: 0x0601E62A RID: 124458 RVA: 0x00A79D41 File Offset: 0x00A77F41
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenSolutionsName400();
			}
		}
	}
}
