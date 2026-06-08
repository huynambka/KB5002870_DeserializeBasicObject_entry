using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030EA RID: 12522
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.6.0")]
	internal class AddDependenciesDependantIdIndex : SPConfigurationDatabaseAction
	{
		// Token: 0x17009B98 RID: 39832
		// (get) Token: 0x0601E463 RID: 124003 RVA: 0x00A788D4 File Offset: 0x00A76AD4
		public override string Description
		{
			get
			{
				return "Add index to support the config collection cache";
			}
		}

		// Token: 0x17009B99 RID: 39833
		// (get) Token: 0x0601E464 RID: 124004 RVA: 0x00A788DB File Offset: 0x00A76ADB
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPConfigDBSqlSchemaUpgradeActions.AddDependenciesDependantIdIndex();
			}
		}
	}
}
