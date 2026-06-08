using System.Collections.Generic;

namespace Microsoft.Office.Server.SiteRetention.WebControls;

public interface ITableViewerData
{
	IEnumerable<TableViewerHeader> Headers { get; }

	IEnumerable<ITableViewerRow> Rows { get; }

	int Columns { get; }

	void AddRow(string clientId, List<string> rowData);

	void RemoveRow(string clientId);

	void UpdateRow(string clientId, List<string> rowData);
}
