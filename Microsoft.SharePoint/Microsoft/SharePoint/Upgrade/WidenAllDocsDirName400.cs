using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003160 RID: 12640
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.4")]
	internal class WidenAllDocsDirName400 : SPContentDatabaseAction
	{
		// Token: 0x17009C79 RID: 40057
		// (get) Token: 0x0601E5C3 RID: 124355 RVA: 0x00A79A4E File Offset: 0x00A77C4E
		public override string Description
		{
			get
			{
				return "Widen AllDocs DirName to support 400 characters.";
			}
		}

		// Token: 0x17009C7A RID: 40058
		// (get) Token: 0x0601E5C4 RID: 124356 RVA: 0x00A79A55 File Offset: 0x00A77C55
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.WidenAllDocsDirName400();
			}
		}
	}
}
