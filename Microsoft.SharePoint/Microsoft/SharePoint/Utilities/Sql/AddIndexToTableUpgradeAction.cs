using System;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CF8 RID: 11512
	internal class AddIndexToTableUpgradeAction : ISchemaUpgradeAction
	{
		// Token: 0x17009152 RID: 37202
		// (get) Token: 0x0601BDBF RID: 114111 RVA: 0x00976E31 File Offset: 0x00975031
		// (set) Token: 0x0601BDC0 RID: 114112 RVA: 0x00976E39 File Offset: 0x00975039
		private string TableName { get; set; }

		// Token: 0x17009153 RID: 37203
		// (get) Token: 0x0601BDC1 RID: 114113 RVA: 0x00976E42 File Offset: 0x00975042
		// (set) Token: 0x0601BDC2 RID: 114114 RVA: 0x00976E4A File Offset: 0x0097504A
		private string Name { get; set; }

		// Token: 0x17009154 RID: 37204
		// (get) Token: 0x0601BDC3 RID: 114115 RVA: 0x00976E53 File Offset: 0x00975053
		// (set) Token: 0x0601BDC4 RID: 114116 RVA: 0x00976E5B File Offset: 0x0097505B
		private IndexType Type { get; set; }

		// Token: 0x17009155 RID: 37205
		// (get) Token: 0x0601BDC5 RID: 114117 RVA: 0x00976E64 File Offset: 0x00975064
		// (set) Token: 0x0601BDC6 RID: 114118 RVA: 0x00976E6C File Offset: 0x0097506C
		private FillFactor Ffactor { get; set; }

		// Token: 0x17009156 RID: 37206
		// (get) Token: 0x0601BDC7 RID: 114119 RVA: 0x00976E75 File Offset: 0x00975075
		// (set) Token: 0x0601BDC8 RID: 114120 RVA: 0x00976E7D File Offset: 0x0097507D
		private string[] Columns { get; set; }

		// Token: 0x17009157 RID: 37207
		// (get) Token: 0x0601BDC9 RID: 114121 RVA: 0x00976E86 File Offset: 0x00975086
		// (set) Token: 0x0601BDCA RID: 114122 RVA: 0x00976E8E File Offset: 0x0097508E
		private bool[] SortAscs { get; set; }

		// Token: 0x17009158 RID: 37208
		// (get) Token: 0x0601BDCB RID: 114123 RVA: 0x00976E97 File Offset: 0x00975097
		// (set) Token: 0x0601BDCC RID: 114124 RVA: 0x00976E9F File Offset: 0x0097509F
		private string[] IncludeCols { get; set; }

		// Token: 0x17009159 RID: 37209
		// (get) Token: 0x0601BDCD RID: 114125 RVA: 0x00976EA8 File Offset: 0x009750A8
		// (set) Token: 0x0601BDCE RID: 114126 RVA: 0x00976EB0 File Offset: 0x009750B0
		private string WhereClause { get; set; }

		// Token: 0x1700915A RID: 37210
		// (get) Token: 0x0601BDCF RID: 114127 RVA: 0x00976EB9 File Offset: 0x009750B9
		// (set) Token: 0x0601BDD0 RID: 114128 RVA: 0x00976EC1 File Offset: 0x009750C1
		private string SchemaName { get; set; }

		// Token: 0x1700915B RID: 37211
		// (get) Token: 0x0601BDD1 RID: 114129 RVA: 0x00976ECA File Offset: 0x009750CA
		// (set) Token: 0x0601BDD2 RID: 114130 RVA: 0x00976ED2 File Offset: 0x009750D2
		private bool CreateOnline { get; set; }

		// Token: 0x0601BDD3 RID: 114131 RVA: 0x00976EDC File Offset: 0x009750DC
		public AddIndexToTableUpgradeAction(string tableName, string indexname, IndexType type, FillFactor ffactor, string[] columns, bool[] sortAsc, string[] includeCols, string whereClause, bool createOnline)
		{
			this.TableName = tableName;
			this.Name = indexname;
			this.Type = type;
			this.Ffactor = ffactor;
			this.Columns = columns;
			this.SortAscs = sortAsc;
			this.IncludeCols = includeCols;
			this.WhereClause = whereClause;
			this.CreateOnline = createOnline;
		}

		// Token: 0x0601BDD4 RID: 114132 RVA: 0x00976F34 File Offset: 0x00975134
		public AddIndexToTableUpgradeAction(string tableName, string indexname, IndexType type, FillFactor ffactor, string[] columns, bool[] sortAsc, string[] includeCols, string whereClause)
			: this(tableName, indexname, type, ffactor, columns, sortAsc, includeCols, whereClause, false)
		{
		}

		// Token: 0x0601BDD5 RID: 114133 RVA: 0x00976F58 File Offset: 0x00975158
		private void GenerateUpgradeScript(SqlSchema schema, TextWriter tw)
		{
			Table table = schema.Tables[this.TableName];
			if (Index.IsIndexTypePK(this.Type) || Index.IsIndexTypeClustered(this.Type))
			{
				throw new ArgumentException("Cannot add new PK, clustered, unique, or non-filtered index " + this.Name);
			}
			if (Index.IsIndexTypeUnique(this.Type))
			{
				if (string.IsNullOrEmpty(this.WhereClause))
				{
					throw new ArgumentException("Cannot add a unique index without a where-clause filter: " + this.Name);
				}
				bool flag = false;
				foreach (Column column in table.SchemaColumns.Values)
				{
					if (column.Nullable && this.WhereClause.IndexOf(column.Name, StringComparison.OrdinalIgnoreCase) >= 0)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					throw new ArgumentException("The index has no NULLable columns in the where-clause filter - cannot allow creation of unique index: " + this.Name);
				}
			}
			string text = string.Empty;
			for (int i = 0; i < this.Columns.Length; i++)
			{
				if (text.Length != 0)
				{
					text += ", ";
				}
				text = text + "[" + this.Columns[i] + "]";
				if (this.SortAscs != null && this.SortAscs[i])
				{
					text += " DESC";
				}
			}
			tw.WriteLine("\r\nIF NOT EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[{2}].[{0}]') AND name = '{1}') ", table.Name, this.Name, schema.SchemaName);
			tw.WriteLine("BEGIN");
			tw.WriteLine("\r\nCREATE {9} {2}{3} INDEX [{1}] ON [{7}].[{0}] ({4}) {5}{6} {8} ", new object[]
			{
				table.Name,
				this.Name,
				"",
				"NONCLUSTERED",
				text,
				(this.IncludeCols == null) ? "" : ("INCLUDE (" + SqlSchema.ArrayToDelimitedString(this.IncludeCols, ",") + ")"),
				string.IsNullOrEmpty(this.WhereClause) ? "" : (" WHERE " + this.WhereClause),
				schema.SchemaName,
				this.CreateOnline ? " WITH (ONLINE = ON)" : "",
				Index.IsIndexTypeUnique(this.Type) ? "UNIQUE" : ""
			});
			tw.WriteLine("END");
			tw.WriteLine("GO");
		}

		// Token: 0x0601BDD6 RID: 114134 RVA: 0x009771E0 File Offset: 0x009753E0
		public void UpdateSchema(SqlSchema schema, TextWriter tw)
		{
			Table table = schema.Tables[this.TableName];
			Index index = new Index(this.Name, table, this.Type, this.Ffactor, this.Columns, this.SortAscs, this.IncludeCols, this.WhereClause, this.CreateOnline);
			schema.AddIndex(index);
			if (tw != null)
			{
				this.GenerateUpgradeScript(schema, tw);
			}
		}
	}
}
