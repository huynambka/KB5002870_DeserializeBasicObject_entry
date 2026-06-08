using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Monitoring;

internal struct LoggingTableIndex
{
	public string IndexName { get; set; }

	public IList<SPColumnDefinition> IndexColumns { get; set; }

	public LoggingTableIndex(string indexName, IList<SPColumnDefinition> indexColumns)
	{
		this = default(LoggingTableIndex);
		IndexName = indexName;
		IndexColumns = indexColumns;
	}
}
