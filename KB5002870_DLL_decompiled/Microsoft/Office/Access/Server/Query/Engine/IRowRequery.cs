using System.Collections.Generic;

namespace Microsoft.Office.Access.Server.Query.Engine;

internal interface IRowRequery
{
	BaseOperator PrepareForRequery(MetaDataCache metaDataCache, string primaryKeyName, IDictionary<string, object> whatIfValues, bool promoteCalculatedColumns);

	IEnumerable<string> GetDependentFields(MetaDataCache metaDataCache, string field);
}
