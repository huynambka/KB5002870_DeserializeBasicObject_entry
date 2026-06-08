using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003130 RID: 12592
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.68.0")]
	internal class AddFilteredTVFForNotDrainedBlobs : SPContentDatabaseAction
	{
		// Token: 0x17009C1A RID: 39962
		// (get) Token: 0x0601E533 RID: 124211 RVA: 0x00A79612 File Offset: 0x00A77812
		public override string Description
		{
			get
			{
				return "Add ABS support for Docstreams table, Add TVF to get not drained blobs ";
			}
		}

		// Token: 0x17009C1B RID: 39963
		// (get) Token: 0x0601E534 RID: 124212 RVA: 0x00A79619 File Offset: 0x00A77819
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddTVF_DocStreams_NotDrainedCIForDrain();
			}
		}
	}
}
