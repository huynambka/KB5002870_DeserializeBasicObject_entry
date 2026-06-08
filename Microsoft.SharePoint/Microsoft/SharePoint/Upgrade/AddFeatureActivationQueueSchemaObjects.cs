using System;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003142 RID: 12610
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.87.0")]
	internal class AddFeatureActivationQueueSchemaObjects : SPContentDatabaseAction
	{
		// Token: 0x17009C3E RID: 39998
		// (get) Token: 0x0601E569 RID: 124265 RVA: 0x00A7979F File Offset: 0x00A7799F
		public override string Description
		{
			get
			{
				return "Add FeatureActivationQueue schema objects.";
			}
		}

		// Token: 0x17009C3F RID: 39999
		// (get) Token: 0x0601E56A RID: 124266 RVA: 0x00A797A6 File Offset: 0x00A779A6
		protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate
		{
			get
			{
				return SPSqlSchemaUpgradeActions.AddFeatureActivationQueueTable();
			}
		}
	}
}
