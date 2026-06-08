using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Access.Services.Data;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.DataServer;

internal class CachedResultSet : IDisposable
{
	private const int RowCollectionGrowBuffer = 10;

	private const int MinCacheSize = 150;

	private const int MaxCacheSize = 1500;

	private const int CacheScale = 3;

	private const int MemoryCacheBuffer = 100;

	private const int MemoryRowBuffer = 50;

	private const int MemoryColSizeStandard = 20;

	internal const string DataTableName = "Data";

	private DataTable m_dataTable;

	private DataTable m_dataTableForImages;

	private int m_totalRows;

	private int m_clientCachePageSize = 50;

	private int m_cacheSize;

	private long m_usedMemory;

	private int m_startRowNumberInCache;

	private int m_endRowNumberInCache;

	private int m_startRowNumberInCacheForImages;

	private int m_endRowNumberInCacheForImages;

	internal string Source { get; private set; }

	internal AccessObjectSchemaStore ObjectSchemaStore { get; private set; }

	internal AccessObjectSchema SourceObjectSchema => ObjectSchemaStore.GetObjectSchema(Source);

	internal FilterInfoEx Filter { get; set; }

	internal string Restriction { get; set; }

	internal string SortExpression { get; set; }

	internal IDictionary<string, object> QueryParameters { get; set; }

	internal IEnumerable<FieldInfo> FieldsInfo { get; set; }

	internal IEnumerable<FieldInfo> ImageFieldsInfo { get; set; }

	internal int ClientPageSize
	{
		get
		{
			return m_clientCachePageSize;
		}
		set
		{
			m_clientCachePageSize = value;
			InitializeCacheSize();
		}
	}

	internal bool RetrieveExactRowCount { get; set; }

	internal bool DoNotPrefetchImages { get; set; }

	internal DataTable DataTable => m_dataTable;

	internal int CacheSize => m_cacheSize;

	internal long UsedMemory => m_usedMemory;

	internal int TotalRows => m_totalRows;

	internal CachedResultSet(string source, AccessObjectSchemaStore objectSchemaStore)
	{
		Source = source;
		ObjectSchemaStore = objectSchemaStore;
		InitializeCacheSize();
		m_dataTable = new DataTable();
		m_dataTable.Locale = CultureInfo.InvariantCulture;
		m_dataTableForImages = new DataTable();
		m_dataTableForImages.Locale = CultureInfo.InvariantCulture;
		m_totalRows = 0;
	}

	public void Dispose()
	{
		if (m_dataTable != null)
		{
			m_dataTable.Dispose();
			m_dataTable = null;
		}
		if (m_dataTableForImages != null)
		{
			m_dataTableForImages.Dispose();
			m_dataTableForImages = null;
		}
	}

	internal void SetFields(ICollection<string> fields)
	{
		FieldsInfo = null;
		ImageFieldsInfo = null;
		ICollection<string> collection = new List<string>(SourceObjectSchema.Columns.Count);
		foreach (Column value in SourceObjectSchema.Columns.Values)
		{
			string name = value.Name;
			if (value.SqlType == SqlDbType.VarBinary && fields.Contains(name, SqlIdentifierComparer.Comparer))
			{
				if (fields is Array)
				{
					fields = new List<string>(fields);
				}
				fields.Remove(name);
				collection.Add(name);
			}
		}
		FieldsInfo = SourceObjectSchema.GetFieldInfos(fields);
		ImageFieldsInfo = SourceObjectSchema.GetFieldInfos(collection);
	}

	internal bool IsDataAvailableInCache(int startRow, int endRow)
	{
		bool flag = true;
		flag &= startRow <= m_endRowNumberInCache && startRow >= m_startRowNumberInCache;
		return flag & (endRow <= m_endRowNumberInCache && endRow >= m_startRowNumberInCache);
	}

	internal bool IsImageDataAvailableInCache(int startRow, int endRow)
	{
		bool flag = true;
		flag &= startRow <= m_endRowNumberInCacheForImages && startRow >= m_startRowNumberInCacheForImages;
		return flag & (endRow <= m_endRowNumberInCacheForImages && endRow >= m_startRowNumberInCacheForImages);
	}

	internal string GetPrimaryKey()
	{
		if (m_dataTable.PrimaryKey.Length > 0)
		{
			return m_dataTable.PrimaryKey[0].ColumnName;
		}
		return null;
	}

	internal DataRow GetDataRow(int keyValue)
	{
		return m_dataTable.Rows.Find(keyValue);
	}

	internal void DeleteRows(List<int> keyValues)
	{
		int num = 0;
		foreach (int keyValue in keyValues)
		{
			DataRow dataRow = m_dataTable.Rows.Find(keyValue);
			if (dataRow != null)
			{
				dataRow.Delete();
				num++;
			}
		}
		m_dataTable.AcceptChanges();
		m_totalRows -= num;
		if (m_totalRows < 0)
		{
			ULS.SendTraceTag(4301538u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "CachedResultSet.TotalRows is less than 0: {0}", m_totalRows);
			m_totalRows = 0;
		}
		ResetMemCount();
		ULS.SendTraceTag(3006880u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "CachedResultSet.DeleteRows: {0} rows deleted from the cache", num);
	}

	internal DataRow UpdateRow(int keyValue, string[] columns, object[] newValues)
	{
		DataRow dataRow = m_dataTable.Rows.Find(keyValue);
		if (dataRow == null)
		{
			return null;
		}
		int num = m_dataTable.Rows.IndexOf(dataRow);
		int num2 = 0;
		if (m_dataTableForImages.Rows.Count > 0)
		{
			num2 = num + m_startRowNumberInCache - m_startRowNumberInCacheForImages;
			if (num2 > m_dataTableForImages.Rows.Count)
			{
				int num3 = m_dataTable.Rows.Count - num;
				num2 = m_dataTableForImages.Rows.Count - num3;
			}
		}
		dataRow.BeginEdit();
		try
		{
			for (int i = 0; i < columns.Length; i++)
			{
				string text = columns[i];
				if (!m_dataTable.Columns.Contains(text))
				{
					continue;
				}
				if (m_dataTableForImages.Columns.Contains(text))
				{
					if (num2 >= 0)
					{
						m_dataTableForImages.Rows[num2][text] = newValues[i];
						dataRow[text] = (Convert.IsDBNull(newValues[i]) ? (-1) : (num2 + m_startRowNumberInCacheForImages));
					}
				}
				else
				{
					dataRow[text] = newValues[i];
				}
			}
		}
		catch (Exception)
		{
			dataRow.CancelEdit();
			throw;
		}
		dataRow.EndEdit();
		ResetMemCount();
		return dataRow;
	}

	internal DataRow[] InsertRows(string[] columns, FieldInfo[] lookupFields, object[][] newValues)
	{
		List<DataRow> list = new List<DataRow>();
		for (int i = 0; i < newValues.Length; i++)
		{
			DataRow dataRow = m_dataTable.NewRow();
			int count = m_dataTable.Rows.Count;
			dataRow.BeginEdit();
			try
			{
				for (int j = 0; j < columns.Length; j++)
				{
					string text = columns[j];
					if (m_dataTable.Columns.Contains(text))
					{
						if (m_dataTableForImages.Columns.Contains(text))
						{
							DataRow dataRow2 = m_dataTableForImages.NewRow();
							dataRow2[text] = newValues[i][j];
							m_dataTableForImages.Rows.Add(dataRow2);
							m_endRowNumberInCacheForImages++;
							dataRow2.AcceptChanges();
							dataRow[text] = (Convert.IsDBNull(newValues[i][j]) ? (-1) : count);
						}
						else
						{
							dataRow[text] = newValues[i][j];
						}
					}
				}
				int num = columns.Length;
				foreach (FieldInfo fieldInfo in lookupFields)
				{
					dataRow[fieldInfo.FieldName] = newValues[i][num++];
				}
				m_dataTable.Rows.Add(dataRow);
				dataRow.AcceptChanges();
				list.Add(dataRow);
				m_totalRows += list.Count();
			}
			catch (Exception)
			{
				dataRow.RejectChanges();
				throw;
			}
		}
		ULS.SendTraceTag(3006882u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "CachedResultSet.InsertRows - Finished adding {0} rows to Cache", newValues.Length);
		ResetMemCount();
		return list.ToArray();
	}

	internal void LoadDataTable(DataTable dataTable, int startRow, int endRow, int totalRows)
	{
		m_startRowNumberInCache = startRow;
		m_endRowNumberInCache = endRow;
		if (m_dataTable != null)
		{
			m_dataTable.Dispose();
		}
		m_dataTable = dataTable;
		m_totalRows = totalRows;
	}

	internal void LoadImageDataTable(DataTable imageDataTable, int startRow, int endRow)
	{
		m_startRowNumberInCacheForImages = startRow;
		m_endRowNumberInCacheForImages = endRow;
		m_dataTableForImages.Dispose();
		m_dataTableForImages = imageDataTable;
		if (m_dataTable.Rows.Count == 0)
		{
			return;
		}
		int i = startRow - m_startRowNumberInCache;
		if (i < 0 || i > m_dataTable.Rows.Count - 1)
		{
			ULS.SendTraceTag(3006883u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.High, "CachedResultSet.RetrieveImages: Invalid start row and end row for requested page: start row ({0}), end row ({1}), total rows in cache ({2})", startRow, endRow, m_dataTable.Rows.Count);
			throw new DataException(AccessServerMessageId.DataException_InvalidPageNumber, null);
		}
		for (int j = 0; j < imageDataTable.Rows.Count; j++)
		{
			for (; i < m_dataTable.Rows.Count && m_dataTable.Rows[i].RowState == DataRowState.Deleted; i++)
			{
			}
			if (i > m_dataTable.Rows.Count - 1)
			{
				break;
			}
			foreach (DataColumn column in m_dataTableForImages.Columns)
			{
				string columnName = column.ColumnName;
				if (imageDataTable.Rows[j][columnName] == DBNull.Value)
				{
					m_dataTable.Rows[i][columnName] = -1;
				}
				else
				{
					m_dataTable.Rows[i][columnName] = startRow + j;
				}
			}
			i++;
		}
	}

	internal DataRow RefreshRow(int keyValue, DataRow newRow)
	{
		DataRow dataRow = m_dataTable.Rows.Find(keyValue);
		if (dataRow == null)
		{
			return null;
		}
		dataRow.BeginEdit();
		try
		{
			int num = m_dataTable.Rows.IndexOf(dataRow);
			int num2 = num + m_startRowNumberInCache - m_startRowNumberInCacheForImages;
			foreach (DataColumn column in newRow.Table.Columns)
			{
				string columnName = column.ColumnName;
				if (!m_dataTable.Columns.Contains(columnName) || m_dataTable.Columns[columnName].ReadOnly)
				{
					continue;
				}
				if (!m_dataTableForImages.Columns.Contains(columnName))
				{
					dataRow[columnName] = newRow[columnName];
					continue;
				}
				if (num2 >= 0 && num2 < m_dataTableForImages.Rows.Count)
				{
					if (Convert.IsDBNull(m_dataTableForImages.Rows[num2][columnName]) && !Convert.IsDBNull(newRow[columnName]))
					{
						dataRow[columnName] = num;
					}
					m_dataTableForImages.Rows[num2][columnName] = newRow[columnName];
				}
				if (Convert.IsDBNull(newRow[columnName]))
				{
					dataRow[columnName] = -1;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3006912u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Unexpected, "CachedResultSet.ResyncCore: Exception thrown trying to update columns in existing row. {{{0}}}", ex);
			dataRow.CancelEdit();
			throw;
		}
		dataRow.EndEdit();
		dataRow.RowError = null;
		ResetMemCount();
		return dataRow;
	}

	internal DataTable GetCachedData(int startRow, int endRow)
	{
		int num = startRow;
		int num2 = endRow - startRow + 1;
		bool flag = false;
		if (num < m_startRowNumberInCache || (m_dataTable.Rows.Count > 0 && num > m_startRowNumberInCache + m_dataTable.Rows.Count - 1) || num2 <= 0)
		{
			flag = true;
		}
		DataTable dataTable = m_dataTable.Clone();
		int num3 = 0;
		try
		{
			dataTable.BeginLoadData();
			for (int i = m_startRowNumberInCache; i < m_startRowNumberInCache + m_dataTable.Rows.Count; i++)
			{
				if (num3 >= num2)
				{
					break;
				}
				if (flag)
				{
					break;
				}
				int index = i - m_startRowNumberInCache;
				if (i < startRow)
				{
					if (m_dataTable.Rows[index].RowState == DataRowState.Deleted)
					{
						startRow++;
					}
				}
				else if (m_dataTable.Rows[index].RowState != DataRowState.Deleted)
				{
					dataTable.Rows.Add(m_dataTable.Rows[index].ItemArray);
					num3++;
				}
			}
		}
		finally
		{
			dataTable.EndLoadData();
		}
		dataTable.TableName = "Data";
		return dataTable;
	}

	internal DataTable GetCachedImageData(int startRow, int endRow)
	{
		DataTable dataTable = m_dataTableForImages.Clone();
		dataTable.TableName = "Data";
		try
		{
			dataTable.BeginLoadData();
			dataTable.Rows.Add(m_dataTableForImages.Rows[startRow - m_startRowNumberInCacheForImages].ItemArray);
		}
		finally
		{
			dataTable.EndLoadData();
		}
		return dataTable;
	}

	private void InitializeCacheSize()
	{
		m_cacheSize = 3 * m_clientCachePageSize;
		m_cacheSize = ((m_cacheSize < 150) ? 150 : m_cacheSize);
		m_cacheSize = ((m_cacheSize > 1500) ? 1500 : m_cacheSize);
		ULS.SendTraceTag(3006915u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "CachedResultSet.InitializeCacheSize: ClientCacheSize and ServerCacheSize are set to {0} and {1}", m_clientCachePageSize, m_cacheSize);
	}

	private long ComputeUsedMemory()
	{
		long num = 100L;
		int num2 = 0;
		List<string> list = new List<string>(3);
		if (SourceObjectSchema == null || m_dataTable == null || m_dataTableForImages == null)
		{
			return num;
		}
		num2 = m_dataTable.Rows.Count;
		num += num2 * 20 + 50;
		foreach (DataColumn column in m_dataTable.Columns)
		{
			if (SourceObjectSchema.Columns.ContainsKey(column.ColumnName) && SourceObjectSchema.Columns[column.ColumnName] is QueryColumn queryColumn)
			{
				if (queryColumn.SqlType == SqlDbType.NVarChar)
				{
					list.Add(queryColumn.Name);
				}
				else if (queryColumn.SqlType != SqlDbType.VarBinary)
				{
					num += num2 * 20 + 50;
				}
			}
		}
		if (list.Count != 0)
		{
			foreach (DataRow row in m_dataTable.Rows)
			{
				foreach (string item in list)
				{
					if (row.RowState != DataRowState.Deleted)
					{
						string text = row[item] as string;
						if (!string.IsNullOrEmpty(text))
						{
							num += text.Length;
						}
					}
				}
			}
		}
		foreach (DataRow row2 in m_dataTableForImages.Rows)
		{
			for (int i = 0; i < m_dataTableForImages.Columns.Count; i++)
			{
				if (row2.RowState != DataRowState.Deleted && row2[i] is byte[] array)
				{
					num += array.Length;
				}
			}
		}
		return num;
	}

	private void ResetMemCount()
	{
		m_usedMemory = ComputeUsedMemory();
	}
}
