using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200319E RID: 12702
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.137.0")]
	internal class UpdateDocStreamsAllToHaveNolock : SPContentDatabaseAction
	{
		// Token: 0x17009CF5 RID: 40181
		// (get) Token: 0x0601E67D RID: 124541 RVA: 0x00A79FA2 File Offset: 0x00A781A2
		public override string Description
		{
			get
			{
				return "Add a nolock tvf for docstreams all";
			}
		}

		// Token: 0x17009CF6 RID: 40182
		// (get) Token: 0x0601E67E RID: 124542 RVA: 0x00A79FA9 File Offset: 0x00A781A9
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.UpdateTVF_DocStreams_All();
			}
		}
	}
}
