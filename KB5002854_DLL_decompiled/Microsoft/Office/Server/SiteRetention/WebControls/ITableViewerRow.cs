using System.Collections.Generic;

namespace Microsoft.Office.Server.SiteRetention.WebControls;

public interface ITableViewerRow
{
	string Id { get; }

	IEnumerable<string> Data { get; }

	IEnumerable<string> DisplayValues { get; }
}
