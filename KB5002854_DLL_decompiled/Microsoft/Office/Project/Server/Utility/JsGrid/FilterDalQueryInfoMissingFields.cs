using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Utility.JsGrid;

internal class FilterDalQueryInfoMissingFields : HashSet<string>
{
	public FilterDalQueryInfoMissingFields()
	{
	}

	public FilterDalQueryInfoMissingFields(IEnumerable<string> collection)
		: base(collection)
	{
	}
}
