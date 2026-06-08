using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003109 RID: 12553
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.24.0")]
	internal class AddABSSupportAddIndex : SPContentDatabaseAction
	{
		// Token: 0x17009BD1 RID: 39889
		// (get) Token: 0x0601E4BE RID: 124094 RVA: 0x00A78C51 File Offset: 0x00A76E51
		public override string Description
		{
			get
			{
				return "Add ABS support for Docstreams table, Add Index. ";
			}
		}

		// Token: 0x17009BD2 RID: 39890
		// (get) Token: 0x0601E4BF RID: 124095 RVA: 0x00A78C58 File Offset: 0x00A76E58
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddABSSupportForDocStreamsAddIndex();
			}
		}
	}
}
