using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003101 RID: 12545
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.16.0")]
	internal class AddTVF_AllSites_All : SPContentDatabaseAction
	{
		// Token: 0x17009BC1 RID: 39873
		// (get) Token: 0x0601E4A6 RID: 124070 RVA: 0x00A78BA1 File Offset: 0x00A76DA1
		public override string Description
		{
			get
			{
				return "Add TVF AllSites_All.";
			}
		}

		// Token: 0x17009BC2 RID: 39874
		// (get) Token: 0x0601E4A7 RID: 124071 RVA: 0x00A78BA8 File Offset: 0x00A76DA8
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddTVF_AllSites_All();
			}
		}
	}
}
