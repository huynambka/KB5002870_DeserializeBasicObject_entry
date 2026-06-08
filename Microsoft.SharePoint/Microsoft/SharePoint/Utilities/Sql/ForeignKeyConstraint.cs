using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CB8 RID: 11448
	[Serializable]
	public class ForeignKeyConstraint
	{
		// Token: 0x170090E4 RID: 37092
		// (get) Token: 0x0601BC57 RID: 113751 RVA: 0x009727A3 File Offset: 0x009709A3
		internal ForeignKeyConstraint.FKOptions Options
		{
			get
			{
				return this.m_opts;
			}
		}

		// Token: 0x170090E5 RID: 37093
		// (get) Token: 0x0601BC58 RID: 113752 RVA: 0x009727AB File Offset: 0x009709AB
		internal string Name
		{
			get
			{
				return this.m_name;
			}
		}

		// Token: 0x170090E6 RID: 37094
		// (get) Token: 0x0601BC59 RID: 113753 RVA: 0x009727B3 File Offset: 0x009709B3
		internal string[] LeftExpressions
		{
			get
			{
				return this.m_tblLeftExps;
			}
		}

		// Token: 0x170090E7 RID: 37095
		// (get) Token: 0x0601BC5A RID: 113754 RVA: 0x009727BB File Offset: 0x009709BB
		internal string[] RightExpressions
		{
			get
			{
				return this.m_tblRightExps;
			}
		}

		// Token: 0x170090E8 RID: 37096
		// (get) Token: 0x0601BC5B RID: 113755 RVA: 0x009727C3 File Offset: 0x009709C3
		internal Table LeftTable
		{
			get
			{
				return this.m_tblLeft;
			}
		}

		// Token: 0x170090E9 RID: 37097
		// (get) Token: 0x0601BC5C RID: 113756 RVA: 0x009727CB File Offset: 0x009709CB
		internal string LeftTableName
		{
			get
			{
				return this.m_tblLeft.Name;
			}
		}

		// Token: 0x170090EA RID: 37098
		// (get) Token: 0x0601BC5D RID: 113757 RVA: 0x009727D8 File Offset: 0x009709D8
		internal string RightTableName
		{
			get
			{
				return this.m_tblRightName;
			}
		}

		// Token: 0x170090EB RID: 37099
		// (get) Token: 0x0601BC5E RID: 113758 RVA: 0x009727E0 File Offset: 0x009709E0
		internal Table RightTable
		{
			get
			{
				if (this.m_tblRight != null)
				{
					return this.m_tblRight;
				}
				return this.m_schema.Tables[this.m_tblRightName];
			}
		}

		// Token: 0x170090EC RID: 37100
		// (get) Token: 0x0601BC5F RID: 113759 RVA: 0x00972807 File Offset: 0x00970A07
		internal IList<Column> LeftCols
		{
			get
			{
				return this.m_colsLeft.AsReadOnly();
			}
		}

		// Token: 0x170090ED RID: 37101
		// (get) Token: 0x0601BC60 RID: 113760 RVA: 0x00972814 File Offset: 0x00970A14
		internal IList<Column> RightCols
		{
			get
			{
				List<Column> list = new List<Column>(this.m_colsRight.Length);
				Table rightTable = this.RightTable;
				foreach (string text in this.m_colsRight)
				{
					Column column = rightTable.LookupLogicalColumns(text);
					if (column == null)
					{
						throw new ArgumentException("Invalid constraint column " + text + " for table " + rightTable.Name);
					}
					list.Add(column);
				}
				return list.AsReadOnly();
			}
		}

		// Token: 0x0601BC61 RID: 113761 RVA: 0x0097288B File Offset: 0x00970A8B
		private static string GetPrimaryTableName(Table primaryTable)
		{
			if (primaryTable == null)
			{
				throw new ArgumentNullException("primaryTable");
			}
			return primaryTable.Name;
		}

		// Token: 0x0601BC62 RID: 113762 RVA: 0x009728A4 File Offset: 0x00970AA4
		public ForeignKeyConstraint(string name, Table foreignTable, IEnumerable<Column> foreignColumns, Table primaryTable, IEnumerable<Column> primaryColumns)
			: this(null, name, foreignTable, ForeignKeyConstraint.ToNamesArray(foreignColumns), new string[0], primaryTable, ForeignKeyConstraint.GetPrimaryTableName(primaryTable), ForeignKeyConstraint.ToNamesArray(primaryColumns), new string[0], ForeignKeyConstraint.FKOptions.None)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (foreignTable == null)
			{
				throw new ArgumentNullException("foreignTable");
			}
			if (foreignColumns == null)
			{
				throw new ArgumentNullException("foreignColumns");
			}
			if (primaryTable == null)
			{
				throw new ArgumentNullException("primaryTable");
			}
			if (primaryColumns == null)
			{
				throw new ArgumentNullException("primaryColumns");
			}
		}

		// Token: 0x0601BC63 RID: 113763 RVA: 0x00972928 File Offset: 0x00970B28
		private static string[] ToNamesArray(IEnumerable<Column> columns)
		{
			int num = 0;
			foreach (Column column in columns)
			{
				num++;
			}
			string[] array = new string[num];
			int num2 = 0;
			foreach (Column column2 in columns)
			{
				array[num2] = column2.Name;
				num2++;
			}
			return array;
		}

		// Token: 0x0601BC64 RID: 113764 RVA: 0x009729C0 File Offset: 0x00970BC0
		internal ForeignKeyConstraint(SqlSchema schm, string fkconsName, Table tblLeft, string[] colsLeft, string[] tblLeftExps, string tblRightName, string[] colsRight, string[] tblRightExps, ForeignKeyConstraint.FKOptions opts)
			: this(schm, fkconsName, tblLeft, colsLeft, tblLeftExps, null, tblRightName, colsRight, tblRightExps, opts)
		{
		}

		// Token: 0x0601BC65 RID: 113765 RVA: 0x009729E4 File Offset: 0x00970BE4
		internal ForeignKeyConstraint(SqlSchema schm, string fkconsName, Table tblLeft, string[] colsLeft, string[] tblLeftExps, Table tblRight, string tblRightName, string[] colsRight, string[] tblRightExps, ForeignKeyConstraint.FKOptions opts)
		{
			this.m_schema = schm;
			this.m_name = fkconsName;
			this.m_opts = opts;
			if (colsLeft.Length != colsRight.Length)
			{
				throw new ArgumentException("Invalid number of constraint columns for tables " + tblLeft.Name + " and " + tblRightName);
			}
			this.m_colsLeft = new List<Column>(colsLeft.Length);
			foreach (string text in colsLeft)
			{
				Column column = tblLeft.LookupLogicalColumns(text);
				if (column == null)
				{
					throw new ArgumentException("Invalid constraint column " + text + " for table " + tblLeft.Name);
				}
				this.m_colsLeft.Add(column);
			}
			this.m_colsRight = colsRight;
			this.m_tblRight = tblRight;
			this.m_tblRightName = tblRightName;
			this.m_tblRightExps = tblRightExps;
			this.m_tblLeft = tblLeft;
			this.m_tblLeftExps = tblLeftExps;
		}

		// Token: 0x0601BC66 RID: 113766 RVA: 0x00972ABC File Offset: 0x00970CBC
		internal static string GetFKOptionsAsString(ForeignKeyConstraint.FKOptions optsIn)
		{
			string text = string.Empty;
			if ((optsIn & ForeignKeyConstraint.FKOptions.OnDeleteCascade) != ForeignKeyConstraint.FKOptions.None)
			{
				text += "ON DELETE CASCADE ";
			}
			if ((optsIn & ForeignKeyConstraint.FKOptions.OnUpdateCascade) != ForeignKeyConstraint.FKOptions.None)
			{
				text += "ON UPDATE CASCADE ";
			}
			return text;
		}

		// Token: 0x0601BC67 RID: 113767 RVA: 0x00972AF4 File Offset: 0x00970CF4
		internal string GetRightPredAndLeftRightJoin(string leftTblName, string rightTblName)
		{
			string text = "1=1";
			int num = 0;
			while (this.RightExpressions != null && num < this.RightExpressions.Length)
			{
				text += string.Format(CultureInfo.InvariantCulture, " AND {2}.{0} {1}", new object[]
				{
					this.RightTable.LookupLogicalColumns(this.RightExpressions[num]).Name,
					this.RightExpressions[num + 1],
					rightTblName
				});
				num += 2;
			}
			for (int i = 0; i < this.LeftCols.Count; i++)
			{
				text += string.Format(CultureInfo.InvariantCulture, " AND {2}.{0} = {3}.{1}", new object[]
				{
					this.LeftCols[i].Name,
					this.RightCols[i].Name,
					leftTblName,
					rightTblName
				});
			}
			return text;
		}

		// Token: 0x0601BC68 RID: 113768 RVA: 0x00972BD8 File Offset: 0x00970DD8
		internal string GetLeftPredicate(string tblName)
		{
			string text = "1=1";
			int num = 0;
			while (this.LeftExpressions != null && num < this.LeftExpressions.Length)
			{
				text += string.Format(CultureInfo.InvariantCulture, " AND {2}.{0} {1}", new object[]
				{
					this.LeftTable.LookupLogicalColumns(this.LeftExpressions[num]).Name,
					this.LeftExpressions[num + 1],
					tblName
				});
				num += 2;
			}
			for (int i = 0; i < this.LeftCols.Count; i++)
			{
				if (this.LeftCols[i].Nullable)
				{
					text += string.Format(CultureInfo.InvariantCulture, " AND {1}.{0} IS NOT NULL", new object[]
					{
						this.LeftCols[i].Name,
						tblName
					});
				}
			}
			return text;
		}

		// Token: 0x0401744A RID: 95306
		private Table m_tblLeft;

		// Token: 0x0401744B RID: 95307
		private Table m_tblRight;

		// Token: 0x0401744C RID: 95308
		private string m_tblRightName;

		// Token: 0x0401744D RID: 95309
		private List<Column> m_colsLeft;

		// Token: 0x0401744E RID: 95310
		private string[] m_colsRight;

		// Token: 0x0401744F RID: 95311
		private string[] m_tblLeftExps;

		// Token: 0x04017450 RID: 95312
		private string[] m_tblRightExps;

		// Token: 0x04017451 RID: 95313
		private SqlSchema m_schema;

		// Token: 0x04017452 RID: 95314
		private string m_name;

		// Token: 0x04017453 RID: 95315
		private ForeignKeyConstraint.FKOptions m_opts;

		// Token: 0x02002CB9 RID: 11449
		[Flags]
		internal enum FKOptions
		{
			// Token: 0x04017455 RID: 95317
			None = 0,
			// Token: 0x04017456 RID: 95318
			OnUpdateCascade = 1,
			// Token: 0x04017457 RID: 95319
			OnDeleteCascade = 2
		}
	}
}
