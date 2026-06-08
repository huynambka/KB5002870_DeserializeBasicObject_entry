using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003187 RID: 12679
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.115.0")]
	internal class AddWebDesignPackageId : SPContentDatabaseAction
	{
		// Token: 0x17009CC7 RID: 40135
		// (get) Token: 0x0601E638 RID: 124472 RVA: 0x00A79DA8 File Offset: 0x00A77FA8
		public override string Description
		{
			get
			{
				return "Add DesignPackageId column to AllWebs table.";
			}
		}

		// Token: 0x17009CC8 RID: 40136
		// (get) Token: 0x0601E639 RID: 124473 RVA: 0x00A79DAF File Offset: 0x00A77FAF
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddWebDesignPackageId();
			}
		}
	}
}
