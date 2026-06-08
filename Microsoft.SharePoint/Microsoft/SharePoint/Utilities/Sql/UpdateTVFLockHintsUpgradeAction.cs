using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CF2 RID: 11506
	internal class UpdateTVFLockHintsUpgradeAction : ISchemaUpgradeAction
	{
		// Token: 0x1700913C RID: 37180
		// (get) Token: 0x0601BD81 RID: 114049 RVA: 0x0097639C File Offset: 0x0097459C
		// (set) Token: 0x0601BD82 RID: 114050 RVA: 0x009763A4 File Offset: 0x009745A4
		private string TableName { get; set; }

		// Token: 0x1700913D RID: 37181
		// (get) Token: 0x0601BD83 RID: 114051 RVA: 0x009763AD File Offset: 0x009745AD
		// (set) Token: 0x0601BD84 RID: 114052 RVA: 0x009763B5 File Offset: 0x009745B5
		private string TvfName { get; set; }

		// Token: 0x1700913E RID: 37182
		// (get) Token: 0x0601BD85 RID: 114053 RVA: 0x009763BE File Offset: 0x009745BE
		// (set) Token: 0x0601BD86 RID: 114054 RVA: 0x009763C6 File Offset: 0x009745C6
		private TVF.LockHint LockHints { get; set; }

		// Token: 0x0601BD87 RID: 114055 RVA: 0x009763CF File Offset: 0x009745CF
		public UpdateTVFLockHintsUpgradeAction(string tableName, string tvfName, TVF.LockHint lockHints)
		{
			this.TableName = tableName;
			this.TvfName = tvfName;
			this.LockHints = lockHints;
		}

		// Token: 0x0601BD88 RID: 114056 RVA: 0x009763EC File Offset: 0x009745EC
		public void UpdateSchema(SqlSchema schema, TextWriter tw)
		{
			Table table = null;
			try
			{
				table = schema.Tables[this.TableName];
			}
			catch (KeyNotFoundException)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Table [{0}] does not exist", new object[] { this.TableName }));
			}
			try
			{
				table.TVFs[this.TvfName].LockHints = this.LockHints;
			}
			catch (KeyNotFoundException)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "TVF [{0}] does not exist", new object[] { this.TvfName }));
			}
		}
	}
}
