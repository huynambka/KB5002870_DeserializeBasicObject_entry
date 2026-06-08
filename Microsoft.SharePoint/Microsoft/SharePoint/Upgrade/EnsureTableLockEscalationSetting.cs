using System;
using System.IO;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003118 RID: 12568
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.40.0")]
	internal class EnsureTableLockEscalationSetting : SPContentDatabaseAction
	{
		// Token: 0x17009BEB RID: 39915
		// (get) Token: 0x0601E4EB RID: 124139 RVA: 0x00A79370 File Offset: 0x00A77570
		public override string Description
		{
			get
			{
				return "Ensure table lock escalation setting for Azure and on-prem.";
			}
		}

		// Token: 0x0601E4EC RID: 124140 RVA: 0x00A79378 File Offset: 0x00A77578
		public override void Upgrade()
		{
			SqlSchema currentSqlSchema = base.DatabaseWssSequence.CurrentSqlSchema;
			foreach (Table table in currentSqlSchema.Tables.Values)
			{
				using (StringWriter stringWriter = new StringWriter())
				{
					currentSqlSchema.GenerateTableOption(table, stringWriter, false);
					base.ExecuteDataDefinitionMethod(this.SqlSession, stringWriter.ToString());
				}
			}
		}
	}
}
