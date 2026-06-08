using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F7F RID: 8063
	internal class SPAssemblyMetaDataRow
	{
		// Token: 0x17006002 RID: 24578
		// (get) Token: 0x06013E46 RID: 81478 RVA: 0x007B35D8 File Offset: 0x007B17D8
		// (set) Token: 0x06013E47 RID: 81479 RVA: 0x007B35E0 File Offset: 0x007B17E0
		public int Index
		{
			get
			{
				return this.rowIndex;
			}
			set
			{
				this.rowIndex = value;
			}
		}

		// Token: 0x17006003 RID: 24579
		// (get) Token: 0x06013E48 RID: 81480 RVA: 0x007B35E9 File Offset: 0x007B17E9
		public SPAssemblyMetaDataTable Table
		{
			get
			{
				return this.table;
			}
		}

		// Token: 0x06013E49 RID: 81481 RVA: 0x007B35F1 File Offset: 0x007B17F1
		public SPAssemblyMetaDataRow(SPAssemblyMetaDataTable table)
		{
			this.table = table;
			this.data = new object[this.table.Columns.Count];
		}

		// Token: 0x06013E4A RID: 81482 RVA: 0x007B3622 File Offset: 0x007B1822
		internal void SetData(int columnIndex, object dataValue)
		{
			this.data[columnIndex] = dataValue;
		}

		// Token: 0x06013E4B RID: 81483 RVA: 0x007B3630 File Offset: 0x007B1830
		public SPAssemblyMetaDataTable GetLookupTable(string columnName)
		{
			SPAssemblyMetaDataColumn column = this.table.GetColumn(columnName);
			if (column == null)
			{
				return null;
			}
			SPAssemblyMetaDataTableLookup spassemblyMetaDataTableLookup = (SPAssemblyMetaDataTableLookup)this.data[column.Index];
			if (spassemblyMetaDataTableLookup.Index > 2147483647L)
			{
				throw new NotImplementedException("LargeTablesNotSupported");
			}
			return this.table.Parser.Tables[(int)spassemblyMetaDataTableLookup.TableId];
		}

		// Token: 0x06013E4C RID: 81484 RVA: 0x007B3698 File Offset: 0x007B1898
		public int GetLookupIndex(string columnName)
		{
			SPAssemblyMetaDataColumn column = this.table.GetColumn(columnName);
			if (column == null)
			{
				return 0;
			}
			SPAssemblyMetaDataTableLookup spassemblyMetaDataTableLookup = (SPAssemblyMetaDataTableLookup)this.data[column.Index];
			if (spassemblyMetaDataTableLookup.Index > 2147483647L)
			{
				throw new NotImplementedException("LargeTablesNotSupported");
			}
			return (int)spassemblyMetaDataTableLookup.Index;
		}

		// Token: 0x06013E4D RID: 81485 RVA: 0x007B36EC File Offset: 0x007B18EC
		public ICollection<SPAssemblyMetaDataRow> GetLookupRowList(string columnName)
		{
			SPAssemblyMetaDataColumn column = this.table.GetColumn(columnName);
			if (column == null)
			{
				return null;
			}
			SPAssemblyMetaDataTableLookup spassemblyMetaDataTableLookup = (SPAssemblyMetaDataTableLookup)this.data[column.Index];
			if (spassemblyMetaDataTableLookup.Index > 2147483647L)
			{
				throw new NotImplementedException("LargeTablesNotSupported");
			}
			SPAssemblyMetaDataTable spassemblyMetaDataTable = this.table.Parser.Tables[(int)spassemblyMetaDataTableLookup.TableId];
			int lookupIndex = this.GetLookupIndex(columnName);
			if (lookupIndex == 0)
			{
				return null;
			}
			List<SPAssemblyMetaDataRow> list = new List<SPAssemblyMetaDataRow>();
			int num;
			if (this.rowIndex < this.Table.Rows.Count - 1)
			{
				num = this.Table.Rows[this.rowIndex + 1].GetLookupIndex(columnName);
			}
			else
			{
				num = (int)spassemblyMetaDataTable.RowCount - 1;
			}
			if ((long)num >= spassemblyMetaDataTable.RowCount)
			{
				num--;
			}
			if ((long)lookupIndex < spassemblyMetaDataTable.RowCount)
			{
				for (int i = lookupIndex; i < num; i++)
				{
					SPAssemblyMetaDataRow spassemblyMetaDataRow = spassemblyMetaDataTable.Rows[i];
					list.Add(spassemblyMetaDataRow);
				}
			}
			return list;
		}

		// Token: 0x06013E4E RID: 81486 RVA: 0x007B37F8 File Offset: 0x007B19F8
		public SPAssemblyMetaDataRow GetLookupRow(string columnName)
		{
			SPAssemblyMetaDataColumn column = this.table.GetColumn(columnName);
			if (column == null)
			{
				return null;
			}
			SPAssemblyMetaDataTableLookup spassemblyMetaDataTableLookup = (SPAssemblyMetaDataTableLookup)this.data[column.Index];
			if (spassemblyMetaDataTableLookup.Index > 2147483647L)
			{
				throw new NotImplementedException("LargeTablesNotSupported");
			}
			SPAssemblyMetaDataTable spassemblyMetaDataTable = this.table.Parser.Tables[(int)spassemblyMetaDataTableLookup.TableId];
			int num = (int)spassemblyMetaDataTableLookup.Index;
			if (num == 0)
			{
				return null;
			}
			return spassemblyMetaDataTable.Rows[num - 1];
		}

		// Token: 0x06013E4F RID: 81487 RVA: 0x007B387C File Offset: 0x007B1A7C
		public int GetIntData(string columnName)
		{
			SPAssemblyMetaDataColumn column = this.table.GetColumn(columnName);
			if (column == null)
			{
				throw new InvalidOperationException("InvalidColumnName");
			}
			object obj = this.data[column.Index];
			if (obj is int)
			{
				return (int)obj;
			}
			byte[] array = obj as byte[];
			if (array != null)
			{
				int num = (int)array[0] + (int)array[1] * 256;
				if (array.Length == 4)
				{
					num += (int)array[2] * 65536 + (int)array[3] * 16777216;
				}
				return num;
			}
			SPAssemblyMetaDataTableLookup spassemblyMetaDataTableLookup = obj as SPAssemblyMetaDataTableLookup;
			if (spassemblyMetaDataTableLookup != null)
			{
				return (int)spassemblyMetaDataTableLookup.Index;
			}
			throw new InvalidOperationException("DataNotFound");
		}

		// Token: 0x06013E50 RID: 81488 RVA: 0x007B3918 File Offset: 0x007B1B18
		public short GetInt16Data(string columnName)
		{
			SPAssemblyMetaDataColumn column = this.table.GetColumn(columnName);
			if (column == null)
			{
				throw new InvalidOperationException("InvalidColumnName");
			}
			object obj = this.data[column.Index];
			if (obj is int)
			{
				return (short)obj;
			}
			byte[] array = obj as byte[];
			if (array != null)
			{
				return (short)((int)array[0] + (int)array[1] * 256);
			}
			throw new InvalidOperationException("DataNotFound");
		}

		// Token: 0x06013E51 RID: 81489 RVA: 0x007B3980 File Offset: 0x007B1B80
		public string GetStringData(string columnName)
		{
			SPAssemblyMetaDataColumn column = this.table.GetColumn(columnName);
			if (column == null)
			{
				return null;
			}
			object obj = this.data[column.Index];
			long num = -1L;
			if (obj is int)
			{
				num = (long)((int)obj);
			}
			else if (obj is long)
			{
				num = (long)obj;
			}
			if (this.table.Parser.StringsHeap.ContainsKey(num))
			{
				return this.table.Parser.StringsHeap[num];
			}
			throw new InvalidOperationException("StringNotFound");
		}

		// Token: 0x0400D09E RID: 53406
		private object[] data;

		// Token: 0x0400D09F RID: 53407
		private int rowIndex = -1;

		// Token: 0x0400D0A0 RID: 53408
		private SPAssemblyMetaDataTable table;
	}
}
