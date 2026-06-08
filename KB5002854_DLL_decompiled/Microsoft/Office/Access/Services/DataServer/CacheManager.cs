using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Access.Services.Data;
using Microsoft.Office.Access.Services.DataServer.WebService;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.DataServer;

internal class CacheManager
{
	private AccessSessionState m_sessionState;

	internal CacheManager(AccessSessionState sessionState)
	{
		m_sessionState = sessionState;
	}

	internal DataTable GetData(Application app, CurrentUser user, string cacheId, int startRow, int endRow, bool refreshData, bool retrieveImage, out int totalRowCount)
	{
		CachedResultSet cachedResultSet = GetCachedResultSet(cacheId);
		totalRowCount = 0;
		m_sessionState.ApproximateRowCounts.TryGetValue(cachedResultSet.Source, out totalRowCount);
		if (cachedResultSet.DoNotPrefetchImages)
		{
			cachedResultSet.ImageFieldsInfo = null;
		}
		if (refreshData)
		{
			RetrieveData(app, user, cacheId, startRow, endRow, out totalRowCount);
			return cachedResultSet.GetCachedData(startRow, endRow);
		}
		if (cachedResultSet.IsDataAvailableInCache(startRow, endRow))
		{
			if (cachedResultSet.ImageFieldsInfo != null && cachedResultSet.ImageFieldsInfo.Any() && !cachedResultSet.IsImageDataAvailableInCache(startRow, endRow))
			{
				RetrieveImages(app, user, cacheId, startRow, endRow);
			}
			if (retrieveImage)
			{
				return cachedResultSet.GetCachedImageData(startRow, endRow);
			}
			totalRowCount = cachedResultSet.TotalRows;
			return cachedResultSet.GetCachedData(startRow, endRow);
		}
		RetrieveData(app, user, cacheId, startRow, endRow, out totalRowCount);
		return cachedResultSet.GetCachedData(startRow, endRow);
	}

	internal int DeleteRows(Application app, CurrentUser user, string cacheId, List<int> keyValues)
	{
		CachedResultSet cachedResultSet = GetCachedResultSet(cacheId);
		AccessObjectSchema sourceObjectSchema = cachedResultSet.SourceObjectSchema;
		List<IDictionary> list = new List<IDictionary>();
		foreach (int keyValue in keyValues)
		{
			IDictionary dictionary = new Dictionary<string, object>();
			dictionary.Add(cachedResultSet.GetPrimaryKey(), keyValue);
			list.Add(dictionary);
		}
		int num = DataProviderRedirector.DeleteRows(app, user, sourceObjectSchema, cachedResultSet.ObjectSchemaStore, list);
		if (num == 0)
		{
			throw new InvalidOperationException("No records were deleted.");
		}
		ULS.SendTraceTag(3006917u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "CacheManager.DeleteRows: {0} rows deleted", num);
		m_sessionState.ApproximateRowCounts[cachedResultSet.Source] = m_sessionState.ApproximateRowCounts[cachedResultSet.Source] - num;
		try
		{
			cachedResultSet.DeleteRows(keyValues);
			return num;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionExTag(3006918u, ULSCat.msoulscat_ACCSRV_Data, ex, null, "CacheManager.DeleteRows: Deleting data from DataProvider succeeded, but an error occurred while deleting rows from the cache");
			throw new DataException(AccessServerMessageId.DataException_CacheFailureAfterSuccessfulCommit, ex);
		}
	}

	internal static int DeleteAllRows(Application app, CurrentUser user, AccessObjectSchema objectSchema, AccessObjectSchemaStore objectSchemaStore)
	{
		int num = DataProviderRedirector.DeleteAllRows(app, user, objectSchema, objectSchemaStore);
		ULS.SendTraceTag(4255880u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "CacheManager.DeleteAllRows: {0} rows deleted", num);
		return num;
	}

	internal DataRow ResyncRow(Application app, CurrentUser user, string cacheId, int keyValue)
	{
		CachedResultSet cachedResultSet = GetCachedResultSet(cacheId);
		ULS.SendTraceTag(3006919u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Verbose, "CachedResultSet.ResyncRow: Attempting to resync row {0}.", keyValue);
		if (keyValue < 0)
		{
			ULS.SendTraceTag(3006920u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.High, "CachedResultSet.ResyncRow: Invalid row key: {0}.", keyValue);
			throw new ArgumentException("Invalid row key", "keyValue");
		}
		if (cachedResultSet.GetPrimaryKey() == null)
		{
			return null;
		}
		return ResyncCore(app, user, cacheId, keyValue, noRemove: false);
	}

	internal DataTable UpdateRow(Application app, CurrentUser user, string cacheId, int keyValue, IDictionary newValues, IDictionary oldValues)
	{
		CachedResultSet cachedResultSet = GetCachedResultSet(cacheId);
		AccessObjectSchema sourceObjectSchema = cachedResultSet.SourceObjectSchema;
		DataRow dataRow = cachedResultSet.GetDataRow(keyValue);
		object[] array = new object[cachedResultSet.DataTable.Columns.Count];
		if (dataRow != null)
		{
			array = dataRow.ItemArray;
		}
		object[] array2 = new object[cachedResultSet.DataTable.Columns.Count];
		string[] array3 = new string[cachedResultSet.DataTable.Columns.Count];
		for (int i = 0; i < cachedResultSet.DataTable.Columns.Count; i++)
		{
			string columnName = cachedResultSet.DataTable.Columns[i].ColumnName;
			array3[i] = columnName;
			if (newValues.Contains(columnName))
			{
				if (newValues[columnName] != null)
				{
					array2[i] = newValues[columnName];
				}
				else
				{
					array2[i] = DBNull.Value;
				}
			}
			else
			{
				array2[i] = null;
			}
			if (array[i] == null && oldValues.Contains(columnName))
			{
				if (oldValues[columnName] != null)
				{
					array[i] = oldValues[columnName];
				}
				else
				{
					array[i] = DBNull.Value;
				}
			}
			if (cachedResultSet.ImageFieldsInfo != null && cachedResultSet.ImageFieldsInfo.Where((FieldInfo fieldInfo) => fieldInfo.FieldName == columnName).Count() > 0)
			{
				array[i] = null;
			}
		}
		ULS.SendTraceTag(3006922u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "CacheManager.UpdateRow - Calling IDataProvider.Update for updating row in source {0}", sourceObjectSchema.ObjectName);
		object[] array4 = DataProviderRedirector.Update(app, user, sourceObjectSchema, m_sessionState.ObjectSchemaStore, keyValue, array3, array2, array, cachedResultSet.QueryParameters);
		try
		{
			DataRow dataRow2 = cachedResultSet.UpdateRow(keyValue, array3, array4);
			if (dataRow2 != null)
			{
				if (DataProviderRedirector.ShouldResyncModifiedRow(sourceObjectSchema))
				{
					dataRow2 = ResyncRow(app, user, cacheId, (int)dataRow2[cachedResultSet.GetPrimaryKey()]);
				}
				ULS.SendTraceTag(3006923u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "CacheManager.UpdateRow - Finished updating row in source {0}, and also updating the corresponding rows in Cache", sourceObjectSchema.ObjectName);
			}
			else
			{
				dataRow2 = cachedResultSet.DataTable.NewRow();
				for (int num = 0; num < array3.Length; num++)
				{
					dataRow2[num] = array4[num];
				}
			}
			DataTable dataTable = cachedResultSet.DataTable.Clone();
			dataTable.TableName = "Data";
			dataTable.BeginLoadData();
			dataTable.Rows.Add(dataRow2.ItemArray);
			dataTable.AcceptChanges();
			return dataTable;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionExTag(3006924u, ULSCat.msoulscat_ACCSRV_Data, ex, null, "CachedResultSet.UpdateRows: Updating data to SQL succeeded, but an error occurred while updating the cache with Updated Values");
			throw new DataException(AccessServerMessageId.DataException_CacheFailureAfterSuccessfulCommit, ex);
		}
	}

	internal DataTable InsertRows(Application app, CurrentUser user, string cacheId, List<IDictionary> values)
	{
		CachedResultSet cachedResultSet = GetCachedResultSet(cacheId);
		AccessObjectSchema sourceObjectSchema = cachedResultSet.SourceObjectSchema;
		if (values == null || values.Count == 0 || values[0] == null || values[0].Count == 0)
		{
			ULS.SendTraceTag(3006925u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.High, "CacheManager.InsertRows - There are no values to Insert. Throwing an exception");
			throw new ArgumentException("The values array is either null or empty", "values");
		}
		string[] identifiers = null;
		object[][] valuesArray = null;
		IEnumerable<FieldInfo> source = cachedResultSet.FieldsInfo.Where((FieldInfo info) => info.IsLookupDisplayField);
		ConvertDictionaryToArraysForInsertion(values, out identifiers, out valuesArray);
		ULS.SendTraceTag(3006926u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "CacheManager.InsertRows - Calling IDataProvider.Insert for inserting rows in source {0}", sourceObjectSchema.ObjectName);
		object[][] array = DataProviderRedirector.Insert(app, user, sourceObjectSchema, identifiers, source.ToArray(), valuesArray, cachedResultSet.QueryParameters);
		m_sessionState.ApproximateRowCounts[cachedResultSet.Source] = m_sessionState.ApproximateRowCounts[cachedResultSet.Source] + array.Length;
		DataRow[] array2;
		try
		{
			IEnumerable<string> source2 = sourceObjectSchema.Columns.Values.Select((Column column) => column.Name);
			array2 = cachedResultSet.InsertRows(source2.ToArray(), source.ToArray(), array);
			for (int num = 0; num < array2.Length; num++)
			{
				if (DataProviderRedirector.ShouldResyncModifiedRow(sourceObjectSchema))
				{
					array2[num] = ResyncRow(app, user, cacheId, (int)array2[num][cachedResultSet.GetPrimaryKey()]);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionExTag(3006927u, ULSCat.msoulscat_ACCSRV_Data, ex, null, "CacheManager.InsertRows: Values were inserted using DataProvider, but an error occurred while inserting the new Values in cache");
			throw new DataException(AccessServerMessageId.DataException_CacheFailureAfterSuccessfulCommit, ex);
		}
		ULS.SendTraceTag(3006928u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "CacheManager.InsertRows - Finished inserting {0} rows in source {1}, and also adding rows to Cache", array.Length, sourceObjectSchema.ObjectName);
		DataTable dataTable = cachedResultSet.DataTable.Clone();
		dataTable.TableName = "Data";
		dataTable.BeginLoadData();
		DataRow[] array3 = array2;
		foreach (DataRow dataRow in array3)
		{
			dataTable.Rows.Add(dataRow.ItemArray);
		}
		dataTable.AcceptChanges();
		return dataTable;
	}

	internal DataTable FixupRow(Application app, CurrentUser user, string cacheId, int key, IDictionary<string, object> whatIfValues)
	{
		CachedResultSet cachedResultSet = GetCachedResultSet(cacheId);
		AccessObjectSchema sourceObjectSchema = cachedResultSet.SourceObjectSchema;
		return DataProviderRedirector.FixupRow(app, user, sourceObjectSchema, key, cachedResultSet.QueryParameters, whatIfValues);
	}

	private CachedResultSet GetCachedResultSet(string cacheId)
	{
		CachedResultSet resultSet = m_sessionState.GetResultSet(cacheId);
		if (resultSet == null)
		{
			throw new DataException(AccessServerMessageId.DataException_CacheOperationInvalid, cacheId);
		}
		return resultSet;
	}

	private void RetrieveData(Application app, CurrentUser user, string cacheId, int startRow, int endRow, out int totalRowCount)
	{
		CachedResultSet cachedResultSet = GetCachedResultSet(cacheId);
		AccessObjectSchema sourceObjectSchema = cachedResultSet.SourceObjectSchema;
		if (cachedResultSet.CacheSize < cachedResultSet.ClientPageSize)
		{
			ULS.SendTraceTag(6561872u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Unexpected, "Cache Size '{0}' is less than Client Page Size '{1}'", cachedResultSet.CacheSize, cachedResultSet.ClientPageSize);
			throw new InvalidOperationException(StringManager.GetString(StringManager.StringId.GenericException_Caption));
		}
		int num = (cachedResultSet.CacheSize - cachedResultSet.ClientPageSize) / 2;
		int startRow2 = startRow - num;
		if (startRow2 < 0)
		{
			startRow2 = 0;
		}
		int endRow2 = endRow + num;
		totalRowCount = 0;
		m_sessionState.ApproximateRowCounts.TryGetValue(cachedResultSet.Source, out totalRowCount);
		DataTable dataTable = DataProviderRedirector.RetrieveData(app, user, sourceObjectSchema, cachedResultSet.FieldsInfo, cachedResultSet.Restriction, cachedResultSet.Filter, cachedResultSet.SortExpression, cachedResultSet.QueryParameters, ref startRow2, ref endRow2, cachedResultSet.ClientPageSize, cachedResultSet.RetrieveExactRowCount, ref totalRowCount);
		if (string.IsNullOrEmpty(cachedResultSet.Restriction) && cachedResultSet.Filter == null)
		{
			m_sessionState.ApproximateRowCounts[cachedResultSet.Source] = totalRowCount;
		}
		if (!m_sessionState.ApproximateRowCounts.ContainsKey(cachedResultSet.Source))
		{
			m_sessionState.ApproximateRowCounts[cachedResultSet.Source] = totalRowCount;
		}
		if (startRow2 > 0 && dataTable.Rows.Count == 0)
		{
			int num2 = endRow - startRow + 1;
			startRow = totalRowCount - num2;
			endRow = totalRowCount - 1;
			startRow = Math.Max(0, startRow);
			RetrieveData(app, user, cacheId, startRow, endRow, out totalRowCount);
		}
		if (cachedResultSet.ImageFieldsInfo != null)
		{
			foreach (string item in cachedResultSet.ImageFieldsInfo.Select((FieldInfo fieldInfo) => fieldInfo.FieldName))
			{
				dataTable.Columns.Add(item, typeof(int));
			}
		}
		foreach (DataColumn column in dataTable.Columns)
		{
			column.ReadOnly = false;
			if (!dataTable.PrimaryKey.Contains(column))
			{
				column.AllowDBNull = true;
			}
		}
		cachedResultSet.LoadDataTable(dataTable, startRow2, endRow2, totalRowCount);
		if (cachedResultSet.ImageFieldsInfo != null && cachedResultSet.ImageFieldsInfo.Count() > 0)
		{
			RetrieveImages(app, user, cacheId, startRow, endRow);
		}
	}

	private void RetrieveImages(Application app, CurrentUser user, string cacheId, int startRow, int endRow)
	{
		CachedResultSet cachedResultSet = GetCachedResultSet(cacheId);
		AccessObjectSchema sourceObjectSchema = cachedResultSet.SourceObjectSchema;
		int value = 0;
		m_sessionState.ApproximateRowCounts.TryGetValue(cachedResultSet.Source, out value);
		DataTable imageDataTable = DataProviderRedirector.RetrieveImages(app, user, sourceObjectSchema, cachedResultSet.ImageFieldsInfo, cachedResultSet.Restriction, cachedResultSet.Filter, cachedResultSet.SortExpression, cachedResultSet.QueryParameters, startRow, endRow, cachedResultSet.RetrieveExactRowCount, ref value);
		m_sessionState.ApproximateRowCounts[cachedResultSet.Source] = value;
		cachedResultSet.LoadImageDataTable(imageDataTable, startRow, endRow);
	}

	private DataRow ResyncCore(Application app, CurrentUser user, string cacheId, int keyValue, bool noRemove)
	{
		CachedResultSet cachedResultSet = GetCachedResultSet(cacheId);
		AccessObjectSchema sourceObjectSchema = cachedResultSet.SourceObjectSchema;
		IDictionary dictionary = new Dictionary<string, object>();
		dictionary.Add(cachedResultSet.GetPrimaryKey(), keyValue);
		DataRow dataRow = cachedResultSet.GetDataRow(keyValue);
		if (dataRow != null)
		{
			DataTable dataTable;
			try
			{
				dataTable = DataProviderRedirector.ResyncRow(app, user, sourceObjectSchema, cachedResultSet.FieldsInfo, dictionary, cachedResultSet.QueryParameters);
			}
			catch (Exception ex)
			{
				dataRow.RowError = "#Error";
				ULS.SendTraceTag(3006931u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "CacheManager.ResyncCore: An unknown error occurred trying to resync a row. {0}", ex.Message);
				return dataRow;
			}
			if (dataTable.Rows.Count == 0)
			{
				if (noRemove)
				{
					ULS.SendTraceTag(3006932u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Verbose, "CacheManager.ResyncCore: An updated/inserted row was not found in the resultset. Possibly because of failed restriction/join criteria.");
				}
				else
				{
					dataRow.RowError = "#Deleted";
					ULS.SendTraceTag(3006933u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Verbose, "CacheManager.ResyncCore: A row was found to be deleted during a refresh operation.");
				}
				return dataRow;
			}
			if (dataTable.Rows.Count > 0)
			{
				dataRow = cachedResultSet.RefreshRow(keyValue, dataTable.Rows[0]);
			}
		}
		return dataRow;
	}

	private static void ConvertDictionaryToArraysForInsertion(List<IDictionary> values, out string[] identifiers, out object[][] valuesArray)
	{
		HashSet<string> hashSet = new HashSet<string>();
		foreach (IDictionary value in values)
		{
			foreach (string key in value.Keys)
			{
				hashSet.Add(key);
			}
		}
		identifiers = hashSet.ToArray();
		valuesArray = new object[values.Count][];
		for (int i = 0; i < values.Count; i++)
		{
			valuesArray[i] = new object[hashSet.Count];
			for (int j = 0; j < hashSet.Count; j++)
			{
				valuesArray[i][j] = values[i][identifiers[j]];
			}
		}
	}
}
