using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CB6 RID: 11446
	[Serializable]
	public class Index
	{
		// Token: 0x170090DA RID: 37082
		// (get) Token: 0x0601BC42 RID: 113730 RVA: 0x009722D4 File Offset: 0x009704D4
		internal string Name
		{
			get
			{
				return this.m_name;
			}
		}

		// Token: 0x170090DB RID: 37083
		// (get) Token: 0x0601BC43 RID: 113731 RVA: 0x009722DC File Offset: 0x009704DC
		internal Table Table
		{
			get
			{
				return this.m_table;
			}
		}

		// Token: 0x170090DC RID: 37084
		// (get) Token: 0x0601BC44 RID: 113732 RVA: 0x009722E4 File Offset: 0x009704E4
		internal IList<Column> Columns
		{
			get
			{
				return this.m_columns.AsReadOnly();
			}
		}

		// Token: 0x170090DD RID: 37085
		// (get) Token: 0x0601BC45 RID: 113733 RVA: 0x009722F1 File Offset: 0x009704F1
		internal IList<Column> IncludeColumns
		{
			get
			{
				if (this.m_includeCols != null)
				{
					return this.m_includeCols.AsReadOnly();
				}
				return null;
			}
		}

		// Token: 0x170090DE RID: 37086
		// (get) Token: 0x0601BC46 RID: 113734 RVA: 0x00972308 File Offset: 0x00970508
		internal IList<bool> SortColumnAsc
		{
			get
			{
				if (this.m_sortAsc != null)
				{
					return this.m_sortAsc.AsReadOnly();
				}
				return null;
			}
		}

		// Token: 0x170090DF RID: 37087
		// (get) Token: 0x0601BC47 RID: 113735 RVA: 0x0097231F File Offset: 0x0097051F
		internal FillFactor FillFactorSetting
		{
			get
			{
				return this.m_factor;
			}
		}

		// Token: 0x170090E0 RID: 37088
		// (get) Token: 0x0601BC48 RID: 113736 RVA: 0x00972328 File Offset: 0x00970528
		internal string FillFactorText
		{
			get
			{
				switch (this.FillFactorSetting)
				{
				case FillFactor.Default:
					return "95";
				case FillFactor.NotFull:
					return "95";
				case FillFactor.Full:
					return "100";
				case FillFactor.NotFullLargeRow:
					return "80";
				default:
					throw new InvalidOperationException("The property FillFactor has an llegal value or there is a missing case in FillFactorText.");
				}
			}
		}

		// Token: 0x170090E1 RID: 37089
		// (get) Token: 0x0601BC49 RID: 113737 RVA: 0x00972376 File Offset: 0x00970576
		internal IndexType Type
		{
			get
			{
				return this.m_type;
			}
		}

		// Token: 0x170090E2 RID: 37090
		// (get) Token: 0x0601BC4A RID: 113738 RVA: 0x0097237E File Offset: 0x0097057E
		internal bool CreateOnline
		{
			get
			{
				return this.m_createOnline;
			}
		}

		// Token: 0x0601BC4B RID: 113739 RVA: 0x00972388 File Offset: 0x00970588
		private static string[] ColumnsToStringArray(IEnumerable<Column> columns)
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

		// Token: 0x0601BC4C RID: 113740 RVA: 0x00972420 File Offset: 0x00970620
		public Index(string name, Table table, IndexType type, IEnumerable<Column> columns)
			: this(name, table, type, FillFactor.Default, Index.ColumnsToStringArray(columns), null, null, null, false)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (table == null)
			{
				throw new ArgumentNullException("table");
			}
			if (columns == null)
			{
				throw new ArgumentNullException("columns");
			}
		}

		// Token: 0x0601BC4D RID: 113741 RVA: 0x00972470 File Offset: 0x00970670
		internal Index(string name, Table table, IndexType type, string[] columns)
			: this(name, table, type, FillFactor.Default, columns, null, null, null, false)
		{
		}

		// Token: 0x0601BC4E RID: 113742 RVA: 0x00972490 File Offset: 0x00970690
		internal Index(string name, Table table, IndexType type, FillFactor ffactor, string[] columns)
			: this(name, table, type, ffactor, columns, null, null, null, false)
		{
		}

		// Token: 0x0601BC4F RID: 113743 RVA: 0x009724B0 File Offset: 0x009706B0
		internal Index(string name, Table table, IndexType type, FillFactor ffactor, string[] columns, bool[] sortAsc, string[] includeCols, string whereClause)
			: this(name, table, type, ffactor, columns, sortAsc, includeCols, whereClause, false)
		{
		}

		// Token: 0x0601BC50 RID: 113744 RVA: 0x009724D4 File Offset: 0x009706D4
		internal Index(string name, Table table, IndexType type, FillFactor ffactor, string[] columns, bool[] sortAsc, string[] includeCols, string whereClause, bool createOnline)
		{
			this.m_name = name;
			this.m_table = table;
			this.m_columns = new List<Column>();
			if (sortAsc != null)
			{
				this.m_sortAsc = new List<bool>(sortAsc);
			}
			this.m_type = type;
			this.m_factor = ffactor;
			this.m_whereClause = whereClause;
			this.m_createOnline = createOnline;
			bool flag = includeCols != null && includeCols.Length > 0;
			foreach (string text in columns)
			{
				Column column = table.LookupLogicalColumns(text);
				if (column == null)
				{
					throw new ArgumentException("Bad column in index. " + name + ":" + text);
				}
				this.m_columns.Add(column);
			}
			if (flag)
			{
				this.m_includeCols = new List<Column>();
				foreach (string text2 in includeCols)
				{
					Column column2 = table.LookupLogicalColumns(text2);
					if (column2 == null)
					{
						throw new ArgumentException("Bad include column in index. " + name + ":" + text2);
					}
					this.m_includeCols.Add(column2);
				}
			}
			if (flag && Index.IsIndexTypePK(type))
			{
				throw new InvalidOperationException("Cannot include columns on a PK");
			}
		}

		// Token: 0x0601BC51 RID: 113745 RVA: 0x009725FC File Offset: 0x009707FC
		internal static bool IsIndexCompatibleForPaging(Index i)
		{
			if (!Index.IsIndexTypeUnique(i.Type))
			{
				return false;
			}
			foreach (Column column in i.Columns)
			{
				if (column.Nullable)
				{
					return false;
				}
				SqlDbType baseType = column.BaseType;
				if (baseType <= SqlDbType.Int)
				{
					switch (baseType)
					{
					case SqlDbType.BigInt:
					case SqlDbType.Bit:
						continue;
					case SqlDbType.Binary:
						break;
					default:
						if (baseType == SqlDbType.Int)
						{
							continue;
						}
						break;
					}
				}
				else
				{
					switch (baseType)
					{
					case SqlDbType.NVarChar:
						break;
					case SqlDbType.Real:
						goto IL_0088;
					case SqlDbType.UniqueIdentifier:
						continue;
					default:
						switch (baseType)
						{
						case SqlDbType.TinyInt:
							continue;
						case SqlDbType.VarBinary:
							break;
						default:
							goto IL_0088;
						}
						break;
					}
					if (column.Size == -1)
					{
						return false;
					}
					continue;
				}
				IL_0088:
				return false;
			}
			return true;
		}

		// Token: 0x0601BC52 RID: 113746 RVA: 0x009726BC File Offset: 0x009708BC
		internal static bool IsIndexTypeUnique(IndexType t)
		{
			switch (t)
			{
			case IndexType.ClusteredPrimaryKey:
			case IndexType.NonClusteredPrimaryKey:
			case IndexType.ClusteredUnique:
			case IndexType.NonClusteredUnique:
				return true;
			}
			return false;
		}

		// Token: 0x0601BC53 RID: 113747 RVA: 0x009726F0 File Offset: 0x009708F0
		internal static bool IsIndexTypePK(IndexType t)
		{
			switch (t)
			{
			case IndexType.ClusteredPrimaryKey:
			case IndexType.NonClusteredPrimaryKey:
				return true;
			default:
				return false;
			}
		}

		// Token: 0x0601BC54 RID: 113748 RVA: 0x00972714 File Offset: 0x00970914
		internal static bool IsIndexTypeClustered(IndexType t)
		{
			switch (t)
			{
			case IndexType.ClusteredPrimaryKey:
			case IndexType.ClusteredNonUnique:
			case IndexType.ClusteredUnique:
				return true;
			}
			return false;
		}

		// Token: 0x170090E3 RID: 37091
		// (get) Token: 0x0601BC55 RID: 113749 RVA: 0x00972740 File Offset: 0x00970940
		internal string WhereClause
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_whereClause))
				{
					return "";
				}
				return string.Format(CultureInfo.InvariantCulture, " WHERE {0}", new object[] { this.m_whereClause });
			}
		}

		// Token: 0x04017441 RID: 95297
		private string m_name;

		// Token: 0x04017442 RID: 95298
		private Table m_table;

		// Token: 0x04017443 RID: 95299
		private List<Column> m_columns;

		// Token: 0x04017444 RID: 95300
		private List<Column> m_includeCols;

		// Token: 0x04017445 RID: 95301
		private IndexType m_type;

		// Token: 0x04017446 RID: 95302
		private FillFactor m_factor;

		// Token: 0x04017447 RID: 95303
		private List<bool> m_sortAsc;

		// Token: 0x04017448 RID: 95304
		private string m_whereClause;

		// Token: 0x04017449 RID: 95305
		private bool m_createOnline;
	}
}
