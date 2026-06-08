using System.Collections;
using System.Collections.Generic;
using System.Data;

namespace Microsoft.Office.Access.Server.Data;

internal interface IDataProvider
{
	DataTable GetData(string source, string restriction);

	DataTable GetData(string source, ICollection<string> fields, string restriction);

	DataTable GetData(string source, ICollection<string> fields, string restriction, IDictionary<string, object> queryParameters);

	int Update(string listName, IDictionary keys, IDictionary values, IDictionary oldValues);

	int Insert(string listName, IDictionary values, out int newKey);

	int Delete(string listName, IDictionary keys);
}
