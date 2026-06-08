using System.Collections;
using System.Collections.Generic;
using System.Data;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;

namespace Microsoft.Office.Access.Services.Data;

internal interface IDataProvider : IReadOnlyDataProvider
{
	int Delete(Application application, CurrentUser user, AccessObjectSchema objectSchema, AccessObjectSchemaStore objectSchemaStore, List<IDictionary> keys);

	int DeleteAll(Application application, CurrentUser user, AccessObjectSchema objectSchema, AccessObjectSchemaStore objectSchemaStore);

	DataTable FixupRow(Application application, CurrentUser user, AccessObjectSchema objectSchema, int key, IDictionary<string, object> queryParameters, IDictionary<string, object> whatIfValues);

	object[] Update(Application application, CurrentUser user, AccessObjectSchema objectSchema, AccessObjectSchemaStore objectSchemaStore, int keyValue, string[] identifiers, object[] newValues, object[] oldValues, IDictionary<string, object> queryParameters);

	object[][] Insert(Application application, CurrentUser user, AccessObjectSchema objectSchema, string[] identifiers, FieldInfo[] lookupFieldInfos, object[][] values, IDictionary<string, object> queryParameters);

	DataTable UpdateNoCache(Application application, CurrentUser user, AccessObjectSchema objectSchema, int keyValue, string[] identifiers, FieldInfo[] lookupFieldInfos, object[] newValues, object[] oldValues, IDictionary<string, object> queryParameters);

	DataTable InsertNoCache(Application application, CurrentUser user, AccessObjectSchema objectSchema, string[] identifiers, FieldInfo[] lookupFieldInfos, object[][] values, IDictionary<string, object> queryParameters);

	int Append(Application application, CurrentUser user, AccessObjectSchema objectSchema, string source, string[] identifiers, object[][] values);

	object[] GetAutoSumValues(Application application, CurrentUser user, AccessObjectSchema objectSchema, string[] autoSumFields, string[] autoSumFunctions, string restriction, IDictionary<string, object> queryParameters);
}
