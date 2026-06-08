using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030EB RID: 12523
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.7.0")]
	internal class AddDependenciesDependantIdTVF : SPConfigurationDatabaseAction
	{
		// Token: 0x17009B9A RID: 39834
		// (get) Token: 0x0601E466 RID: 124006 RVA: 0x00A788EA File Offset: 0x00A76AEA
		public override string Description
		{
			get
			{
				return "Add TVF to support the config collection cache";
			}
		}

		// Token: 0x17009B9B RID: 39835
		// (get) Token: 0x0601E467 RID: 124007 RVA: 0x00A788F1 File Offset: 0x00A76AF1
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPConfigDBSqlSchemaUpgradeActions.AddDependenciesDependantIdTVF();
			}
		}
	}
}
