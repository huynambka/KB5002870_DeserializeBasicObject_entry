using System;
using System.Collections;
using System.Data;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C45 RID: 3141
	internal class SPUsageTableDefinition : IEnumerable
	{
		// Token: 0x06008727 RID: 34599 RVA: 0x003C014A File Offset: 0x003BE34A
		public SPUsageTableDefinition(string tableName)
		{
			if (string.IsNullOrEmpty(tableName))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7648274U, ULSCat.msoulscat_WSS_General, "tableName", typeof(ArgumentNullException));
			}
			this.m_name = tableName;
		}

		// Token: 0x17002847 RID: 10311
		// (get) Token: 0x06008728 RID: 34600 RVA: 0x003C017F File Offset: 0x003BE37F
		public string Name
		{
			get
			{
				return this.m_name;
			}
		}

		// Token: 0x06008729 RID: 34601 RVA: 0x003C0187 File Offset: 0x003BE387
		public void AddColumn(string columnName, SqlDbType columnType)
		{
			this.AddColumn(columnName, columnType, -1);
		}

		// Token: 0x0600872A RID: 34602 RVA: 0x003C0194 File Offset: 0x003BE394
		public void AddColumn(string name, SqlDbType type, int length)
		{
			if (string.IsNullOrEmpty(name))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7648275U, ULSCat.msoulscat_WSS_General, "name", typeof(ArgumentNullException));
			}
			if (this.m_columns == null)
			{
				this.m_columns = new ArrayList();
			}
			if (this.GetColumnByColumnName(name) != null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7648276U, ULSCat.msoulscat_WSS_General, "name", typeof(ArgumentException));
			}
			int count = this.m_columns.Count;
			SPUsageColumnDefinition spusageColumnDefinition = new SPUsageColumnDefinition(name, type, length, count);
			this.m_columns.Add(spusageColumnDefinition);
		}

		// Token: 0x17002848 RID: 10312
		public SPUsageColumnDefinition this[string columnName]
		{
			get
			{
				return this.GetColumnByColumnName(columnName);
			}
		}

		// Token: 0x0600872C RID: 34604 RVA: 0x003C022F File Offset: 0x003BE42F
		public IEnumerator GetEnumerator()
		{
			return this.m_columns.GetEnumerator();
		}

		// Token: 0x0600872D RID: 34605 RVA: 0x003C023C File Offset: 0x003BE43C
		private SPUsageColumnDefinition GetColumnByColumnName(string columnName)
		{
			if (this.m_columns == null || this.m_columns.Count == 0)
			{
				return null;
			}
			foreach (object obj in this.m_columns)
			{
				SPUsageColumnDefinition spusageColumnDefinition = (SPUsageColumnDefinition)obj;
				if (spusageColumnDefinition.Equals(columnName))
				{
					return spusageColumnDefinition;
				}
			}
			return null;
		}

		// Token: 0x04004BEE RID: 19438
		private string m_name;

		// Token: 0x04004BEF RID: 19439
		private ArrayList m_columns;
	}
}
