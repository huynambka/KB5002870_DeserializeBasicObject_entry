using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CF9 RID: 11513
	internal class UpdateTVFRestrictionsUpgradeAction : ISchemaUpgradeAction
	{
		// Token: 0x1700915C RID: 37212
		// (get) Token: 0x0601BDD7 RID: 114135 RVA: 0x00977248 File Offset: 0x00975448
		// (set) Token: 0x0601BDD8 RID: 114136 RVA: 0x00977250 File Offset: 0x00975450
		private string TableName { get; set; }

		// Token: 0x1700915D RID: 37213
		// (get) Token: 0x0601BDD9 RID: 114137 RVA: 0x00977259 File Offset: 0x00975459
		// (set) Token: 0x0601BDDA RID: 114138 RVA: 0x00977261 File Offset: 0x00975461
		private string TvfName { get; set; }

		// Token: 0x1700915E RID: 37214
		// (get) Token: 0x0601BDDB RID: 114139 RVA: 0x0097726A File Offset: 0x0097546A
		// (set) Token: 0x0601BDDC RID: 114140 RVA: 0x00977272 File Offset: 0x00975472
		private List<Restriction> Restrictions { get; set; }

		// Token: 0x0601BDDD RID: 114141 RVA: 0x0097727B File Offset: 0x0097547B
		public UpdateTVFRestrictionsUpgradeAction(string tableName, string tvfName, List<Restriction> restrictions)
		{
			this.TableName = tableName;
			this.TvfName = tvfName;
			this.Restrictions = restrictions;
		}

		// Token: 0x0601BDDE RID: 114142 RVA: 0x00977298 File Offset: 0x00975498
		private void GenerateUpgradeScript(SqlSchema schema, TextWriter tw)
		{
			TVF tvf = null;
			try
			{
				tvf = schema.Tables[this.TableName].TVFs[this.TvfName];
			}
			catch (Exception)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "TVF [{0}] does not exist", new object[] { this.TvfName }));
			}
			SPDataAccessPermissionManager spdataAccessPermissionManager = new SPDataAccessPermissionManager(schema.SchemaName);
			tvf.GenerateTVF(tw, true, true, spdataAccessPermissionManager, schema.SchemaName);
		}

		// Token: 0x0601BDDF RID: 114143 RVA: 0x00977320 File Offset: 0x00975520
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
			TVF tvf = null;
			try
			{
				tvf = table.TVFs[this.TvfName];
			}
			catch (KeyNotFoundException)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "TVF [{0}] does not exist", new object[] { this.TvfName }));
			}
			tvf.UpdateRestrictions(this.Restrictions);
			if (tw != null)
			{
				this.GenerateUpgradeScript(schema, tw);
			}
		}
	}
}
