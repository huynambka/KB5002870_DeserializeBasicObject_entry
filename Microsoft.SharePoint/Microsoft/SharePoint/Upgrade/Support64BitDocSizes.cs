using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003121 RID: 12577
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.52.0")]
	internal class Support64BitDocSizes : SPContentDatabaseAction
	{
		// Token: 0x17009BFC RID: 39932
		// (get) Token: 0x0601E506 RID: 124166 RVA: 0x00A794C8 File Offset: 0x00A776C8
		public override string Description
		{
			get
			{
				return "Support 64-bit AllDocs Size";
			}
		}

		// Token: 0x17009BFD RID: 39933
		// (get) Token: 0x0601E507 RID: 124167 RVA: 0x00A794CF File Offset: 0x00A776CF
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddDocsSizeWrite();
			}
		}
	}
}
