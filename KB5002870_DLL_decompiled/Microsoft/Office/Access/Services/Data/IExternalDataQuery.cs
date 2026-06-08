using System.Collections.Generic;

namespace Microsoft.Office.Access.Services.Data;

internal interface IExternalDataQuery
{
	IEnumerable<IField> GetQuerySchema();

	IEnumerable<object[]> GetRows();
}
