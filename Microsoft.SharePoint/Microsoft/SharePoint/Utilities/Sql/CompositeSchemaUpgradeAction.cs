using System;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CFA RID: 11514
	internal class CompositeSchemaUpgradeAction : ISchemaUpgradeAction
	{
		// Token: 0x1700915F RID: 37215
		// (get) Token: 0x0601BDE0 RID: 114144 RVA: 0x009773DC File Offset: 0x009755DC
		// (set) Token: 0x0601BDE1 RID: 114145 RVA: 0x009773E4 File Offset: 0x009755E4
		public ISchemaUpgradeAction[] ChildUpgradeActions { get; private set; }

		// Token: 0x0601BDE2 RID: 114146 RVA: 0x009773F0 File Offset: 0x009755F0
		public CompositeSchemaUpgradeAction(params ISchemaUpgradeAction[] upgradeActions)
		{
			int num = ((upgradeActions != null) ? upgradeActions.Length : 0);
			this.ChildUpgradeActions = new ISchemaUpgradeAction[num];
			for (int i = 0; i < num; i++)
			{
				this.ChildUpgradeActions[i] = upgradeActions[i];
			}
		}

		// Token: 0x0601BDE3 RID: 114147 RVA: 0x00977430 File Offset: 0x00975630
		public void UpdateSchema(SqlSchema schema, TextWriter tw)
		{
			foreach (ISchemaUpgradeAction schemaUpgradeAction in this.ChildUpgradeActions)
			{
				schemaUpgradeAction.UpdateSchema(schema, tw);
			}
		}
	}
}
