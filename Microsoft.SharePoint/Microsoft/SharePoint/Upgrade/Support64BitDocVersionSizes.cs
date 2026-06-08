using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003120 RID: 12576
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.51.0")]
	internal class Support64BitDocVersionSizes : SPContentDatabaseAction
	{
		// Token: 0x17009BFA RID: 39930
		// (get) Token: 0x0601E503 RID: 124163 RVA: 0x00A794B2 File Offset: 0x00A776B2
		public override string Description
		{
			get
			{
				return "Support 64-bit AllDocVersions Size";
			}
		}

		// Token: 0x17009BFB RID: 39931
		// (get) Token: 0x0601E504 RID: 124164 RVA: 0x00A794B9 File Offset: 0x00A776B9
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddDocVersionsSizeWrite();
			}
		}
	}
}
