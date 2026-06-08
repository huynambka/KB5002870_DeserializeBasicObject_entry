using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using Microsoft.Office.Access.Services.Data;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;

namespace Microsoft.Office.Access.Services.DataServer;

internal static class DataProviderRedirector
{
	private static IDataProvider LocalOnlyDataProvider => SqlDataProvider.Default;

	internal static DataTable RetrieveData(Application app, CurrentUser user, AccessObjectSchema objectSchema, IEnumerable<FieldInfo> fieldsInfo, string restriction, FilterInfoEx filterInfo, string sortExpression, IDictionary<string, object> queryParameters, ref int startRow, ref int endRow, int clientCachePageSize, bool retrieveExactRowCount, ref int totalRowCount)
	{
		IReadOnlyDataProvider externalCompatableDataProviderForObject = GetExternalCompatableDataProviderForObject(objectSchema);
		if (ExternalDataRedirector.IsExternalProvider(externalCompatableDataProviderForObject))
		{
			startRow = 0;
			int num = endRow + 1;
			if (num == clientCachePageSize + 1)
			{
				num = clientCachePageSize;
			}
			int val = clientCachePageSize * 2;
			int num2 = Math.Max(val, num * 4);
			endRow = num2 - 1;
		}
		DataTable data = externalCompatableDataProviderForObject.GetData(app, user, objectSchema, fieldsInfo, restriction, filterInfo, sortExpression, queryParameters, startRow + 1, endRow + 1, retrieveExactRowCount, ref totalRowCount);
		if (ExternalDataRedirector.IsExternalProvider(externalCompatableDataProviderForObject) && retrieveExactRowCount)
		{
			startRow = 0;
			endRow = data.Rows.Count - 1;
		}
		return data;
	}

	internal static DataTable RetrieveDataNoCache(Application app, CurrentUser user, AccessObjectSchema objectSchema, IEnumerable<FieldInfo> fieldsInfo, string restriction, FilterInfoEx filterInfo, string sortExpression, IDictionary<string, object> queryParameters, int startRow, int endRow, bool retrieveExactRowCount, ref int totalRowCount)
	{
		IReadOnlyDataProvider externalCompatableDataProviderForObject = GetExternalCompatableDataProviderForObject(objectSchema);
		return externalCompatableDataProviderForObject.GetData(app, user, objectSchema, fieldsInfo, restriction, filterInfo, sortExpression, queryParameters, startRow + 1, endRow + 1, retrieveExactRowCount, ref totalRowCount);
	}

	internal static DataTable RetrieveImages(Application app, CurrentUser user, AccessObjectSchema objectSchema, IEnumerable<FieldInfo> imageFieldsInfo, string restriction, FilterInfoEx filterInfo, string sortExpression, IDictionary<string, object> queryParameters, int startRow, int endRow, bool retrieveExactRowCount, ref int totalRowCount)
	{
		return LocalOnlyDataProvider.GetData(app, user, objectSchema, imageFieldsInfo, restriction, filterInfo, sortExpression, queryParameters, startRow + 1, endRow + 1, retrieveExactRowCount, ref totalRowCount);
	}

	internal static object[] GetAutoSumValues(Application app, CurrentUser user, AccessObjectSchema objectSchema, string[] autoSumFields, string[] autoSumFunctions, string restriction, IDictionary<string, object> queryParameters)
	{
		return LocalOnlyDataProvider.GetAutoSumValues(app, user, objectSchema, autoSumFields, autoSumFunctions, restriction, queryParameters);
	}

	internal static DataTable GetSearchData(Application app, CurrentUser user, AccessObjectSchema objectSchema, string source, string boundField, string primaryDisplayField, string secondaryDisplayField, string primaryLookupDisplayField, string secondaryLookupDisplayField, int maxResults, string userInput)
	{
		IReadOnlyDataProvider externalCompatableDataProviderForObject = GetExternalCompatableDataProviderForObject(objectSchema);
		return externalCompatableDataProviderForObject.GetSearchData(app, user, objectSchema, source, boundField, primaryDisplayField, secondaryDisplayField, primaryLookupDisplayField, secondaryLookupDisplayField, maxResults, userInput);
	}

	internal static DataTable GetDistinctValues(Application app, CurrentUser user, AccessObjectSchema objectSchema, IEnumerable<FieldInfo> fieldsInfo, string columnName, string restriction, FilterInfoEx filter, IDictionary<string, object> queryParameters, int maximumRows)
	{
		IReadOnlyDataProvider externalCompatableDataProviderForObject = GetExternalCompatableDataProviderForObject(objectSchema);
		return externalCompatableDataProviderForObject.GetDistinctValues(app, user, objectSchema, fieldsInfo, columnName, restriction, filter, queryParameters, maximumRows);
	}

	internal static object[] Update(Application app, CurrentUser user, AccessObjectSchema objectSchema, AccessObjectSchemaStore objectSchemaStore, int keyValue, string[] identifiers, object[] newValues, object[] oldValues, IDictionary<string, object> queryParameters)
	{
		return LocalOnlyDataProvider.Update(app, user, objectSchema, objectSchemaStore, keyValue, identifiers, newValues, oldValues, queryParameters);
	}

	internal static object[][] Insert(Application app, CurrentUser user, AccessObjectSchema objectSchema, string[] identifiers, FieldInfo[] lookupFieldInfos, object[][] valuesToInsert, IDictionary<string, object> queryParameters)
	{
		return LocalOnlyDataProvider.Insert(app, user, objectSchema, identifiers, lookupFieldInfos, valuesToInsert, queryParameters);
	}

	internal static DataTable UpdateNoCache(Application app, CurrentUser user, AccessObjectSchema objectSchema, int keyValue, string[] identifiers, FieldInfo[] lookupFieldInfos, object[] newValues, object[] oldValues, IDictionary<string, object> queryParameters)
	{
		return LocalOnlyDataProvider.UpdateNoCache(app, user, objectSchema, keyValue, identifiers, lookupFieldInfos, newValues, oldValues, queryParameters);
	}

	internal static DataTable InsertNoCache(Application app, CurrentUser user, AccessObjectSchema objectSchema, string[] identifiers, FieldInfo[] lookupFieldInfos, object[][] valuesToInsert, IDictionary<string, object> queryParameters)
	{
		return LocalOnlyDataProvider.InsertNoCache(app, user, objectSchema, identifiers, lookupFieldInfos, valuesToInsert, queryParameters);
	}

	internal static int DeleteRows(Application app, CurrentUser user, AccessObjectSchema objectSchema, AccessObjectSchemaStore objectSchemaStore, List<IDictionary> conditions)
	{
		return LocalOnlyDataProvider.Delete(app, user, objectSchema, objectSchemaStore, conditions);
	}

	internal static int DeleteAllRows(Application app, CurrentUser user, AccessObjectSchema objectSchema, AccessObjectSchemaStore objectSchemaStore)
	{
		return LocalOnlyDataProvider.DeleteAll(app, user, objectSchema, objectSchemaStore);
	}

	internal static bool ShouldResyncModifiedRow(AccessObjectSchema objectSchema)
	{
		IReadOnlyDataProvider externalCompatableDataProviderForObject = GetExternalCompatableDataProviderForObject(objectSchema);
		return externalCompatableDataProviderForObject.ShouldResyncModifiedRow();
	}

	internal static DataTable ResyncRow(Application app, CurrentUser user, AccessObjectSchema objectSchema, IEnumerable<FieldInfo> fieldsInfo, IDictionary conditions, IDictionary<string, object> queryParameters)
	{
		IReadOnlyDataProvider externalCompatableDataProviderForObject = GetExternalCompatableDataProviderForObject(objectSchema);
		return externalCompatableDataProviderForObject.ResyncRow(app, user, objectSchema, fieldsInfo, conditions, queryParameters);
	}

	internal static DataTable FixupRow(Application app, CurrentUser user, AccessObjectSchema objectSchema, int key, IDictionary<string, object> queryParameters, IDictionary<string, object> whatIfValues)
	{
		return LocalOnlyDataProvider.FixupRow(app, user, objectSchema, key, queryParameters, whatIfValues);
	}

	internal static IDictionary<string, int> GetApproximateRowCountForAllTables(Application app, CurrentUser user)
	{
		return SqlDataProvider.GetApproximateRowCountForAllTables(app, user);
	}

	internal static int UpdateImage(Application app, CurrentUser user, string recordSource, string fieldName, int keyValue, byte[] newImageValue)
	{
		return SqlDataProvider.UpdateImage(app, user, recordSource, fieldName, keyValue, newImageValue);
	}

	internal static byte[] RetrieveImage(Application app, CurrentUser user, string recordSource, string fieldName, int keyValue)
	{
		return SqlDataProvider.RetrieveImage(app, user, recordSource, fieldName, keyValue);
	}

	private static IReadOnlyDataProvider GetExternalCompatableDataProviderForObject(AccessObjectSchema objectSchema)
	{
		IReadOnlyDataProvider readOnlyDataProvider = ExternalDataRedirector.GetProviderIfExternal(objectSchema);
		if (readOnlyDataProvider == null)
		{
			readOnlyDataProvider = LocalOnlyDataProvider;
		}
		return readOnlyDataProvider;
	}
}
