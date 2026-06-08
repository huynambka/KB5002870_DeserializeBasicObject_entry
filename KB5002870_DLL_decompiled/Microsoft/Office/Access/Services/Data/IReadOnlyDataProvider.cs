using System.Collections;
using System.Collections.Generic;
using System.Data;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;

namespace Microsoft.Office.Access.Services.Data;

internal interface IReadOnlyDataProvider
{
	DataTable GetData(Application application, CurrentUser user, AccessObjectSchema objectSchema, IEnumerable<FieldInfo> fields, string restriction, FilterInfoEx filter, string sortExpression, IDictionary<string, object> queryParameters, int startRow, int endRow, bool retrieveExactRowCount, ref int totalRowCount);

	DataTable GetSearchData(Application application, CurrentUser user, AccessObjectSchema objectSchema, string sourceName, string boundField, string primaryDisplayField, string secondaryDisplayField, string primaryLookupDisplayField, string secondaryLookupDisplayField, int maxResults, string userInput);

	DataTable GetDistinctValues(Application application, CurrentUser user, AccessObjectSchema objectSchema, IEnumerable<FieldInfo> fields, string columnName, string restriction, FilterInfoEx filter, IDictionary<string, object> queryParameters, int maximumRows);

	DataTable ResyncRow(Application application, CurrentUser user, AccessObjectSchema objectSchema, IEnumerable<FieldInfo> fields, IDictionary conditions, IDictionary<string, object> queryParameters);

	bool ShouldResyncModifiedRow();
}
