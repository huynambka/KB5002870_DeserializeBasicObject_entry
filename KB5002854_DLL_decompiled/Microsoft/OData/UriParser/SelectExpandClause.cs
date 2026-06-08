using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Microsoft.OData.UriParser;

public sealed class SelectExpandClause
{
	private ReadOnlyCollection<SelectItem> selectedItems;

	private bool? allSelected;

	public IEnumerable<SelectItem> SelectedItems => selectedItems.AsEnumerable();

	public bool AllSelected => allSelected.Value;

	public SelectExpandClause(IEnumerable<SelectItem> selectedItems, bool allSelected)
	{
		this.selectedItems = ((selectedItems != null) ? new ReadOnlyCollection<SelectItem>(selectedItems.ToList()) : new ReadOnlyCollection<SelectItem>(new List<SelectItem>()));
		this.allSelected = allSelected;
	}

	internal void AddToSelectedItems(SelectItem itemToAdd)
	{
		ExceptionUtils.CheckArgumentNotNull(itemToAdd, "itemToAdd");
		if (selectedItems.Any((SelectItem x) => x is WildcardSelectItem) && IsStructuralOrNavigationPropertySelectionItem(itemToAdd))
		{
			return;
		}
		bool flag = itemToAdd is WildcardSelectItem;
		List<SelectItem> list = new List<SelectItem>();
		foreach (SelectItem selectedItem in selectedItems)
		{
			if (flag)
			{
				if (!IsStructuralSelectionItem(selectedItem))
				{
					list.Add(selectedItem);
				}
			}
			else
			{
				list.Add(selectedItem);
			}
		}
		list.Add(itemToAdd);
		selectedItems = new ReadOnlyCollection<SelectItem>(list);
	}

	internal void SetAllSelected(bool newValue)
	{
		allSelected = newValue;
	}

	private static bool IsStructuralOrNavigationPropertySelectionItem(SelectItem selectItem)
	{
		if (selectItem is PathSelectItem pathSelectItem)
		{
			if (!(pathSelectItem.SelectedPath.LastSegment is NavigationPropertySegment))
			{
				return pathSelectItem.SelectedPath.LastSegment is PropertySegment;
			}
			return true;
		}
		return false;
	}

	private static bool IsStructuralSelectionItem(SelectItem selectItem)
	{
		if (selectItem is PathSelectItem pathSelectItem)
		{
			return pathSelectItem.SelectedPath.LastSegment is PropertySegment;
		}
		return false;
	}
}
