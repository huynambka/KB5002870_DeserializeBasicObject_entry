using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030F7 RID: 12535
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.5.0")]
	internal class AddEventCacheEx : SPContentDatabaseAction
	{
		// Token: 0x17009BAD RID: 39853
		// (get) Token: 0x0601E488 RID: 124040 RVA: 0x00A78AC5 File Offset: 0x00A76CC5
		public override string Description
		{
			get
			{
				return "Add EventCacheEx table.";
			}
		}

		// Token: 0x17009BAE RID: 39854
		// (get) Token: 0x0601E489 RID: 124041 RVA: 0x00A78ACC File Offset: 0x00A76CCC
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddEventCacheExTable();
			}
		}

		// Token: 0x040192FF RID: 103167
		internal const string SchemaVersion = "16.0.5.0";
	}
}
