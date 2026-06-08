using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003141 RID: 12609
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.85.0")]
	internal class AddFeatureLockSchemaObjects : SPContentDatabaseAction
	{
		// Token: 0x17009C3C RID: 39996
		// (get) Token: 0x0601E566 RID: 124262 RVA: 0x00A79789 File Offset: 0x00A77989
		public override string Description
		{
			get
			{
				return "Add FeatureLock schema objects.";
			}
		}

		// Token: 0x17009C3D RID: 39997
		// (get) Token: 0x0601E567 RID: 124263 RVA: 0x00A79790 File Offset: 0x00A77990
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddFeatureLockTable();
			}
		}
	}
}
