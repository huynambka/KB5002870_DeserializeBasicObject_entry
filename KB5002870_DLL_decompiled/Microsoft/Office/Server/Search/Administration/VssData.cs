using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Administration;

internal class VssData
{
	public string GroupComponentName { get; private set; }

	public List<string> IndexPaths { get; private set; }

	public VssData(string groupComponentName, IEnumerable<string> indexPaths)
	{
		GroupComponentName = groupComponentName;
		IndexPaths = new List<string>();
		IndexPaths.AddRange(indexPaths);
	}
}
