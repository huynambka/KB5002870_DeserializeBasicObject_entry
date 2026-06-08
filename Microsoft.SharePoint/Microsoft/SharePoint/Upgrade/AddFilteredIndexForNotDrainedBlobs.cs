using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200312F RID: 12591
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.67.0")]
	internal class AddFilteredIndexForNotDrainedBlobs : SPContentDatabaseAction
	{
		// Token: 0x17009C18 RID: 39960
		// (get) Token: 0x0601E530 RID: 124208 RVA: 0x00A795FC File Offset: 0x00A777FC
		public override string Description
		{
			get
			{
				return "Add ABS support for Docstreams table, Add filtered Index to get the not drained blobs. ";
			}
		}

		// Token: 0x17009C19 RID: 39961
		// (get) Token: 0x0601E531 RID: 124209 RVA: 0x00A79603 File Offset: 0x00A77803
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddDocStreamsAddNonDrainedIndex();
			}
		}
	}
}
