using System.Collections.Generic;
using System.Linq;

namespace Microsoft.OData.UriParser;

internal sealed class SelectExpandClauseFinisher
{
	public static void AddExplicitNavPropLinksWhereNecessary(SelectExpandClause clause)
	{
		IEnumerable<SelectItem> selectedItems = clause.SelectedItems;
		bool flag = selectedItems.Any((SelectItem x) => x is PathSelectItem);
		IEnumerable<ODataSelectPath> source = from item in selectedItems.OfType<PathSelectItem>()
			select item.SelectedPath;
		foreach (ExpandedNavigationSelectItem navigationSelect in selectedItems.Where((SelectItem I) => (object)I.GetType() == typeof(ExpandedNavigationSelectItem)))
		{
			if (flag && !source.Any((ODataSelectPath x) => x.Equals(navigationSelect.PathToNavigationProperty.ToSelectPath())))
			{
				clause.AddToSelectedItems(new PathSelectItem(navigationSelect.PathToNavigationProperty.ToSelectPath()));
			}
			AddExplicitNavPropLinksWhereNecessary(navigationSelect.SelectAndExpand);
		}
		foreach (ExpandedReferenceSelectItem navigationSelect2 in selectedItems.Where((SelectItem I) => (object)I.GetType() == typeof(ExpandedReferenceSelectItem)))
		{
			if (flag && !source.Any((ODataSelectPath x) => x.Equals(navigationSelect2.PathToNavigationProperty.ToSelectPath())))
			{
				clause.AddToSelectedItems(new PathSelectItem(navigationSelect2.PathToNavigationProperty.ToSelectPath()));
			}
		}
	}
}
