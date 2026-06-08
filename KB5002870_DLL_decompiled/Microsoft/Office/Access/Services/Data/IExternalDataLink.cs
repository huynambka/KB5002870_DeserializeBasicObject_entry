using System;
using System.Collections.Generic;

namespace Microsoft.Office.Access.Services.Data;

internal interface IExternalDataLink : IDisposable
{
	Type ItemType { get; }

	IEnumerable<IField> GetLinkSchema();

	IExternalDataQuery ExecuteQuery(QueryInfo qi, int maxRows);

	string GetPropertyNameFromColumn(string columnName);
}
