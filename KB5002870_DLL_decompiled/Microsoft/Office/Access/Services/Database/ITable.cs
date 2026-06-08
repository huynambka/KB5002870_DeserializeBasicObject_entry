using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace Microsoft.Office.Access.Services.Database;

internal interface ITable
{
	string Name { get; }

	void AddData(DataTable data);

	void DeleteData(IDictionary<string, object> filters = null);

	void UpdateData(IDictionary<string, object> columns, IDictionary<string, object> filters = null);

	void CreateIndex(string name, string column, bool clustered = false);

	DataTable GetData(IDictionary<string, object> filters = null, IList<string> columns = null, CultureInfo cultureInfo = null);

	int CountRows(IDictionary<string, object> filters = null);
}
