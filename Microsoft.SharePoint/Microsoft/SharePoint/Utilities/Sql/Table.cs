using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CC5 RID: 11461
	[Serializable]
	public class Table
	{
		// Token: 0x17009102 RID: 37122
		// (get) Token: 0x0601BC8F RID: 113807 RVA: 0x0097323F File Offset: 0x0097143F
		internal Column PartitionColumn
		{
			get
			{
				return this.m_partitionKeyCol;
			}
		}

		// Token: 0x17009103 RID: 37123
		// (get) Token: 0x0601BC90 RID: 113808 RVA: 0x00973247 File Offset: 0x00971447
		internal bool AllowLockEscalation
		{
			get
			{
				return this.m_allowLockEscalation;
			}
		}

		// Token: 0x17009104 RID: 37124
		// (get) Token: 0x0601BC91 RID: 113809 RVA: 0x0097324F File Offset: 0x0097144F
		// (set) Token: 0x0601BC92 RID: 113810 RVA: 0x00973257 File Offset: 0x00971457
		internal PartitionOptions BackupSetting
		{
			get
			{
				return this.m_backuprestore;
			}
			set
			{
				this.m_backuprestore = value;
			}
		}

		// Token: 0x17009105 RID: 37125
		// (get) Token: 0x0601BC93 RID: 113811 RVA: 0x00973260 File Offset: 0x00971460
		internal LargeValueTypesOffRowOption LargeValuesOffRow
		{
			get
			{
				return this.m_blobsOffRow;
			}
		}

		// Token: 0x17009106 RID: 37126
		// (get) Token: 0x0601BC94 RID: 113812 RVA: 0x00973268 File Offset: 0x00971468
		internal Dictionary<string, Column> SchemaColumns
		{
			get
			{
				return this.m_columns;
			}
		}

		// Token: 0x17009107 RID: 37127
		// (get) Token: 0x0601BC95 RID: 113813 RVA: 0x00973270 File Offset: 0x00971470
		internal Dictionary<string, TVF> TVFs
		{
			get
			{
				return this.m_tvfs;
			}
		}

		// Token: 0x17009108 RID: 37128
		// (get) Token: 0x0601BC96 RID: 113814 RVA: 0x00973278 File Offset: 0x00971478
		internal Dictionary<string, Index> Indicies
		{
			get
			{
				return this.m_indicies;
			}
		}

		// Token: 0x17009109 RID: 37129
		// (get) Token: 0x0601BC97 RID: 113815 RVA: 0x00973280 File Offset: 0x00971480
		internal string Name
		{
			get
			{
				return this.m_name;
			}
		}

		// Token: 0x0601BC98 RID: 113816 RVA: 0x00973288 File Offset: 0x00971488
		private static bool IsPrimaryKeyIndexType(IndexType it)
		{
			return it == IndexType.ClusteredPrimaryKey || it == IndexType.NonClusteredPrimaryKey;
		}

		// Token: 0x0601BC99 RID: 113817 RVA: 0x00973294 File Offset: 0x00971494
		internal IEnumerable<Column> GetPrimaryKeyColumns()
		{
			List<Column> list = new List<Column>();
			foreach (Index index in this.Indicies.Values)
			{
				if (Table.IsPrimaryKeyIndexType(index.Type))
				{
					using (IEnumerator<Column> enumerator2 = index.Columns.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							Column column = enumerator2.Current;
							list.Add(column);
						}
						break;
					}
				}
			}
			return list;
		}

		// Token: 0x0601BC9A RID: 113818 RVA: 0x0097333C File Offset: 0x0097153C
		internal Column LookupPhysicalColumns(string colName)
		{
			foreach (Column column in this.GetPhysicalColumns())
			{
				if (column.Name.Equals(colName, StringComparison.OrdinalIgnoreCase))
				{
					return column;
				}
			}
			throw new InvalidOperationException("Could not find physical column " + colName + " in table " + this.Name);
		}

		// Token: 0x0601BC9B RID: 113819 RVA: 0x009733B4 File Offset: 0x009715B4
		internal Column LookupLogicalColumns(string colName)
		{
			foreach (Column column in this.GetLogicalColumns())
			{
				if (column.Name.Equals(colName, StringComparison.OrdinalIgnoreCase))
				{
					return column;
				}
			}
			throw new InvalidOperationException("Could not find logical column " + colName + " in table " + this.Name);
		}

		// Token: 0x0601BC9C RID: 113820 RVA: 0x009735E0 File Offset: 0x009717E0
		internal IEnumerable<Column> GetPhysicalColumns()
		{
			foreach (Column col in this.m_columns.Values)
			{
				if (!(col is ComputedColumn) && (!this.m_hasColumnSet || !(col is SparseColumn)))
				{
					yield return col;
				}
			}
			yield break;
		}

		// Token: 0x0601BC9D RID: 113821 RVA: 0x00973798 File Offset: 0x00971998
		internal IEnumerable<Column> GetLogicalColumns()
		{
			foreach (Column col in this.m_columns.Values)
			{
				if (!(col is SparseColumnSet))
				{
					yield return col;
				}
			}
			yield break;
		}

		// Token: 0x0601BC9E RID: 113822 RVA: 0x009737B8 File Offset: 0x009719B8
		internal string GetQueryForPaging(Index idx, List<Restriction> paramNames, string schemaName, string lockHint)
		{
			string text = null;
			if (idx == null || !Index.IsIndexCompatibleForPaging(idx))
			{
				throw new ArgumentNullException();
			}
			if (paramNames.Count != idx.Columns.Count)
			{
				throw new ArgumentOutOfRangeException();
			}
			bool flag = false;
			if (!string.IsNullOrEmpty(idx.WhereClause))
			{
				string text2 = idx.WhereClause.Replace("WHERE", "");
				text += string.Format(CultureInfo.InvariantCulture, "({0}) AND (", new object[] { text2 });
			}
			for (int i = 0; i < idx.Columns.Count; i++)
			{
				string text3 = "@" + paramNames[i].ParamName;
				if (paramNames[i] is ParameterPagingRestriction)
				{
					text = text + idx.Columns[i].Name + " > " + text3;
					if (i < idx.Columns.Count - 1)
					{
						text += string.Format(CultureInfo.InvariantCulture, " OR ({0} = {1} AND (", new object[]
						{
							idx.Columns[i].Name,
							text3
						});
					}
				}
				else
				{
					flag = true;
					text += string.Format(CultureInfo.InvariantCulture, "{0} AND ((", new object[] { paramNames[i].GetWhere(idx.Table) });
				}
			}
			string text4 = string.Empty;
			if (!string.IsNullOrEmpty(idx.WhereClause))
			{
				text4 = string.Format(CultureInfo.InvariantCulture, " INDEX={0}", new object[] { idx.Name });
			}
			else if (flag)
			{
				string text5 = string.Empty;
				for (int j = 0; j < paramNames.Count; j++)
				{
					Restriction restriction = paramNames[j];
					if (!(restriction.GetType() == typeof(ParameterRestriction)))
					{
						break;
					}
					if (text5.Length == 0)
					{
						text5 += restriction.ParamName;
					}
					else
					{
						text5 = text5 + "," + restriction.ParamName;
					}
				}
				text4 = string.Format(CultureInfo.InvariantCulture, "FORCESEEK({0}({1}))", new object[] { idx.Name, text5 });
			}
			else
			{
				text4 = string.Format(CultureInfo.InvariantCulture, "FORCESCAN, INDEX={0}", new object[] { idx.Name });
			}
			if (!string.IsNullOrWhiteSpace(lockHint))
			{
				text4 = lockHint + text4;
			}
			for (int k = 0; k < idx.Columns.Count - 1; k++)
			{
				text += "))";
			}
			if (!string.IsNullOrEmpty(idx.WhereClause))
			{
				text += ")";
			}
			return string.Format(CultureInfo.InvariantCulture, "\r\n    SELECT\r\n        *\r\n    FROM\r\n        [{3}].[{0}] WITH ({1})\r\n    WHERE\r\n        {2}", new object[]
			{
				idx.Table.Name,
				text4,
				text,
				schemaName
			});
		}

		// Token: 0x0601BC9F RID: 113823 RVA: 0x00973AB2 File Offset: 0x00971CB2
		public Table(string name, PartitionOptions partOpts, IEnumerable<Column> columns, bool partitioned, LargeValueTypesOffRowOption largeValueTypesOption)
			: this(name, partOpts, largeValueTypesOption, partitioned ? "SiteId" : null, Table.ToArray<Column>(columns))
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (columns == null)
			{
				throw new ArgumentNullException("columns");
			}
		}

		// Token: 0x0601BCA0 RID: 113824 RVA: 0x00973AEC File Offset: 0x00971CEC
		internal Table(string name, PartitionOptions partOpts, LargeValueTypesOffRowOption blobsOffRow, string partitionKeyCol, Column[] columns)
			: this(name, partOpts, blobsOffRow, false, partitionKeyCol, columns)
		{
		}

		// Token: 0x0601BCA1 RID: 113825 RVA: 0x00973AFC File Offset: 0x00971CFC
		internal Table(string name, PartitionOptions partOpts, LargeValueTypesOffRowOption blobsOffRow, bool allowLockEscalation, string partitionKeyCol, Column[] columns)
		{
			this.m_name = name;
			this.m_backuprestore = partOpts;
			this.m_blobsOffRow = blobsOffRow;
			this.m_allowLockEscalation = allowLockEscalation;
			this.m_columns = new Dictionary<string, Column>(StringComparer.OrdinalIgnoreCase);
			this.m_tvfs = new Dictionary<string, TVF>(StringComparer.OrdinalIgnoreCase);
			this.AddColumns(columns);
			if (partitionKeyCol != null)
			{
				this.m_partitionKeyCol = this.SchemaColumns[partitionKeyCol];
			}
		}

		// Token: 0x0601BCA2 RID: 113826 RVA: 0x00973B7C File Offset: 0x00971D7C
		private static T[] ToArray<T>(IEnumerable<T> enumerable)
		{
			int num = 0;
			foreach (T t in enumerable)
			{
				num++;
			}
			T[] array = new T[num];
			int num2 = 0;
			foreach (T t2 in enumerable)
			{
				array[num2] = t2;
				num2++;
			}
			return array;
		}

		// Token: 0x0601BCA3 RID: 113827 RVA: 0x00973C14 File Offset: 0x00971E14
		internal static bool CanSerializeAndDeserialize(PartitionOptions bt)
		{
			return (bt & PartitionOptions.ShouldBackupAndRestore) != PartitionOptions.None;
		}

		// Token: 0x0601BCA4 RID: 113828 RVA: 0x00973C1F File Offset: 0x00971E1F
		internal static bool CanDelete(PartitionOptions bt)
		{
			return (bt & PartitionOptions.ShouldDelete) != PartitionOptions.None;
		}

		// Token: 0x0601BCA5 RID: 113829 RVA: 0x00973C2A File Offset: 0x00971E2A
		internal static bool NeedsPartitionColumn(PartitionOptions bt)
		{
			return Table.CanSerializeAndDeserialize(bt) || Table.CanDelete(bt);
		}

		// Token: 0x0601BCA6 RID: 113830 RVA: 0x00973C3C File Offset: 0x00971E3C
		internal bool HasIdentity()
		{
			foreach (Column column in this.GetLogicalColumns())
			{
				if (column is IdentityColumn)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0601BCA7 RID: 113831 RVA: 0x00973C94 File Offset: 0x00971E94
		internal void AddColumns(Column[] columns)
		{
			foreach (Column column in columns)
			{
				if (column is SparseColumnSet)
				{
					this.m_hasColumnSet = true;
				}
				this.m_columns.Add(column.Name, column);
			}
		}

		// Token: 0x0601BCA8 RID: 113832 RVA: 0x00973CD8 File Offset: 0x00971ED8
		internal void AddColumnsNoDuplicate(Column[] columns)
		{
			foreach (Column column in columns)
			{
				if (column is SparseColumnSet)
				{
					this.m_hasColumnSet = true;
				}
				this.m_columns[column.Name] = column;
			}
		}

		// Token: 0x1700910A RID: 37130
		// (get) Token: 0x0601BCA9 RID: 113833 RVA: 0x00973D1A File Offset: 0x00971F1A
		// (set) Token: 0x0601BCAA RID: 113834 RVA: 0x00973D22 File Offset: 0x00971F22
		internal virtual bool HasCustomCopySql { get; set; }

		// Token: 0x0401747D RID: 95357
		private string m_name;

		// Token: 0x0401747E RID: 95358
		private Dictionary<string, TVF> m_tvfs;

		// Token: 0x0401747F RID: 95359
		private Dictionary<string, Column> m_columns;

		// Token: 0x04017480 RID: 95360
		private PartitionOptions m_backuprestore;

		// Token: 0x04017481 RID: 95361
		private Column m_partitionKeyCol;

		// Token: 0x04017482 RID: 95362
		private LargeValueTypesOffRowOption m_blobsOffRow;

		// Token: 0x04017483 RID: 95363
		private bool m_allowLockEscalation;

		// Token: 0x04017484 RID: 95364
		private bool m_hasColumnSet;

		// Token: 0x04017485 RID: 95365
		private Dictionary<string, Index> m_indicies = new Dictionary<string, Index>(StringComparer.OrdinalIgnoreCase);
	}
}
