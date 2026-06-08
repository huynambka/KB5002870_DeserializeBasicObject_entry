using System.Collections.Generic;
using System.Web.OData.Query;

namespace Microsoft.Vroom.Helpers;

internal interface ICamlFieldMapper
{
	ISet<string> GetRequestedFieldNames(ODataQueryOptions queryOptions);
}
