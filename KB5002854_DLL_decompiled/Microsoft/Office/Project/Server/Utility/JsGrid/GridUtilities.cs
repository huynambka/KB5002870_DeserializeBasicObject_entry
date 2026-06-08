using System.Collections.Generic;
using Microsoft.SharePoint.JSGrid;

namespace Microsoft.Office.Project.Server.Utility.JsGrid;

internal static class GridUtilities
{
	public static IEnumerable<Update> GetUpdates(this IEnumerable<Change> changes)
	{
		return Change.GetUpdates(changes);
	}
}
