using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200310A RID: 12554
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.25.0")]
	internal class AddABSSupportAddTVF : SPContentDatabaseAction
	{
		// Token: 0x17009BD3 RID: 39891
		// (get) Token: 0x0601E4C1 RID: 124097 RVA: 0x00A78C67 File Offset: 0x00A76E67
		public override string Description
		{
			get
			{
				return "Add ABS support for Docstreams table, Add TVF ";
			}
		}

		// Token: 0x17009BD4 RID: 39892
		// (get) Token: 0x0601E4C2 RID: 124098 RVA: 0x00A78C6E File Offset: 0x00A76E6E
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddTVF_DocStreams_SiteIdABSId();
			}
		}
	}
}
