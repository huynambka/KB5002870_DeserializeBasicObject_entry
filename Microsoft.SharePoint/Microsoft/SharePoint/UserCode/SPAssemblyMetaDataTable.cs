using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F81 RID: 8065
	internal class SPAssemblyMetaDataTable
	{
		// Token: 0x17006004 RID: 24580
		// (get) Token: 0x06013E52 RID: 81490 RVA: 0x007B3A0A File Offset: 0x007B1C0A
		public SPAssemblyMetaDataTableId Id
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x17006005 RID: 24581
		// (get) Token: 0x06013E53 RID: 81491 RVA: 0x007B3A12 File Offset: 0x007B1C12
		public IList<SPAssemblyMetaDataColumn> Columns
		{
			get
			{
				return this.columns;
			}
		}

		// Token: 0x17006006 RID: 24582
		// (get) Token: 0x06013E54 RID: 81492 RVA: 0x007B3A1A File Offset: 0x007B1C1A
		public IList<SPAssemblyMetaDataRow> Rows
		{
			get
			{
				return this.rows;
			}
		}

		// Token: 0x17006007 RID: 24583
		// (get) Token: 0x06013E55 RID: 81493 RVA: 0x007B3A22 File Offset: 0x007B1C22
		public SPAssemblyParser Parser
		{
			get
			{
				return this.parser;
			}
		}

		// Token: 0x17006008 RID: 24584
		// (get) Token: 0x06013E56 RID: 81494 RVA: 0x007B3A2A File Offset: 0x007B1C2A
		// (set) Token: 0x06013E57 RID: 81495 RVA: 0x007B3A32 File Offset: 0x007B1C32
		public long RowCount
		{
			get
			{
				return this.rowCount;
			}
			set
			{
				this.rowCount = value;
			}
		}

		// Token: 0x17006009 RID: 24585
		// (get) Token: 0x06013E58 RID: 81496 RVA: 0x007B3A3B File Offset: 0x007B1C3B
		// (set) Token: 0x06013E59 RID: 81497 RVA: 0x007B3A43 File Offset: 0x007B1C43
		public bool IsValid
		{
			get
			{
				return this.isValid;
			}
			set
			{
				this.isValid = value;
			}
		}

		// Token: 0x1700600A RID: 24586
		// (get) Token: 0x06013E5A RID: 81498 RVA: 0x007B3A4C File Offset: 0x007B1C4C
		// (set) Token: 0x06013E5B RID: 81499 RVA: 0x007B3A54 File Offset: 0x007B1C54
		public bool IsSorted
		{
			get
			{
				return this.isSorted;
			}
			set
			{
				this.isSorted = value;
			}
		}

		// Token: 0x1700600B RID: 24587
		// (get) Token: 0x06013E5C RID: 81500 RVA: 0x007B3A5D File Offset: 0x007B1C5D
		// (set) Token: 0x06013E5D RID: 81501 RVA: 0x007B3A65 File Offset: 0x007B1C65
		public string Name
		{
			get
			{
				return this.m_name;
			}
			set
			{
				this.m_name = value;
			}
		}

		// Token: 0x06013E5E RID: 81502 RVA: 0x007B3A6E File Offset: 0x007B1C6E
		public SPAssemblyMetaDataTable(SPAssemblyParser parser, SPAssemblyMetaDataTableId id)
		{
			this.id = id;
			this.parser = parser;
			this.columns = new List<SPAssemblyMetaDataColumn>();
			this.rows = new List<SPAssemblyMetaDataRow>();
		}

		// Token: 0x06013E5F RID: 81503 RVA: 0x007B3AA8 File Offset: 0x007B1CA8
		public SPAssemblyMetaDataColumn AddColumn(string name, SPAssemblyMetaDataColumnType type)
		{
			SPAssemblyMetaDataColumn spassemblyMetaDataColumn = new SPAssemblyMetaDataColumn(this);
			spassemblyMetaDataColumn.Name = name;
			spassemblyMetaDataColumn.Type = type;
			spassemblyMetaDataColumn.Index = this.columns.Count;
			spassemblyMetaDataColumn.SetTargetTableIndexes(null);
			this.columns.Add(spassemblyMetaDataColumn);
			return spassemblyMetaDataColumn;
		}

		// Token: 0x06013E60 RID: 81504 RVA: 0x007B3AF0 File Offset: 0x007B1CF0
		public SPAssemblyMetaDataColumn AddColumn(string name, SPAssemblyMetaDataColumnType type, SPCodedIndexType codedIndexType)
		{
			SPAssemblyMetaDataColumn spassemblyMetaDataColumn = new SPAssemblyMetaDataColumn(this);
			spassemblyMetaDataColumn.Name = name;
			spassemblyMetaDataColumn.Type = type;
			spassemblyMetaDataColumn.Index = this.columns.Count;
			spassemblyMetaDataColumn.CodedIndexType = codedIndexType;
			this.columns.Add(spassemblyMetaDataColumn);
			return spassemblyMetaDataColumn;
		}

		// Token: 0x06013E61 RID: 81505 RVA: 0x007B3B38 File Offset: 0x007B1D38
		public SPAssemblyMetaDataColumn AddColumn(string name, SPAssemblyMetaDataColumnType type, SPAssemblyMetaDataTableId tableIndex)
		{
			SPAssemblyMetaDataColumn spassemblyMetaDataColumn = new SPAssemblyMetaDataColumn(this);
			spassemblyMetaDataColumn.Name = name;
			spassemblyMetaDataColumn.Type = type;
			spassemblyMetaDataColumn.Index = this.columns.Count;
			spassemblyMetaDataColumn.SetTargetTableIndexes(new SPAssemblyMetaDataTableId[] { tableIndex });
			this.columns.Add(spassemblyMetaDataColumn);
			return spassemblyMetaDataColumn;
		}

		// Token: 0x06013E62 RID: 81506 RVA: 0x007B3B8C File Offset: 0x007B1D8C
		public SPAssemblyMetaDataColumn GetColumn(string name)
		{
			if (this.columnsByName == null)
			{
				this.columnsByName = new Dictionary<string, SPAssemblyMetaDataColumn>();
				foreach (SPAssemblyMetaDataColumn spassemblyMetaDataColumn in this.columns)
				{
					this.columnsByName.Add(spassemblyMetaDataColumn.Name, spassemblyMetaDataColumn);
				}
			}
			if (this.columnsByName.ContainsKey(name))
			{
				return this.columnsByName[name];
			}
			return null;
		}

		// Token: 0x06013E63 RID: 81507 RVA: 0x007B3C1C File Offset: 0x007B1E1C
		public SPAssemblyMetaDataRow AddRow()
		{
			SPAssemblyMetaDataRow spassemblyMetaDataRow = new SPAssemblyMetaDataRow(this);
			spassemblyMetaDataRow.Index = this.Rows.Count;
			this.Rows.Add(spassemblyMetaDataRow);
			return spassemblyMetaDataRow;
		}

		// Token: 0x0400D0D0 RID: 53456
		private List<SPAssemblyMetaDataColumn> columns;

		// Token: 0x0400D0D1 RID: 53457
		private List<SPAssemblyMetaDataRow> rows;

		// Token: 0x0400D0D2 RID: 53458
		private string m_name;

		// Token: 0x0400D0D3 RID: 53459
		private SPAssemblyParser parser;

		// Token: 0x0400D0D4 RID: 53460
		private bool isValid = true;

		// Token: 0x0400D0D5 RID: 53461
		private bool isSorted = true;

		// Token: 0x0400D0D6 RID: 53462
		private long rowCount;

		// Token: 0x0400D0D7 RID: 53463
		private SPAssemblyMetaDataTableId id;

		// Token: 0x0400D0D8 RID: 53464
		private Dictionary<string, SPAssemblyMetaDataColumn> columnsByName;
	}
}
