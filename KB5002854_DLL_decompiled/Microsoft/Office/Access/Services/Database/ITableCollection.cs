using System.Collections.Generic;

namespace Microsoft.Office.Access.Services.Database;

internal interface ITableCollection
{
	ITable Get(string tableName);

	void Create(string tableName, IDictionary<string, ColumnDataType> definition);

	void Delete(string tableName);

	bool Exists(string tableName);

	int Count(string pattern = null);
}
