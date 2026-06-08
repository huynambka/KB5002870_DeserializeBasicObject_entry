using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.Portal.WebControls;

internal abstract class SelectPropertyEditor<WPType, LogicalType> : StringPropertyEditor<WPType, LogicalType, DropDownList> where WPType : WebPart
{
	private sealed class ListItemComparer : IComparer<ListItem>
	{
		public static readonly ListItemComparer Instance = new ListItemComparer();

		private ListItemComparer()
		{
		}

		public int Compare(ListItem a, ListItem b)
		{
			return string.Compare(a.Text, b.Text, StringComparison.CurrentCultureIgnoreCase);
		}
	}

	private bool sorted;

	private bool needsResort;

	protected DropDownList List => base.EditControl;

	protected DropDownList ListWithItems
	{
		get
		{
			EnsureItemsPopulated();
			return List;
		}
	}

	protected bool Sorted
	{
		get
		{
			return sorted;
		}
		set
		{
			sorted = (needsResort = value);
		}
	}

	protected override string RawValue
	{
		get
		{
			if (base.Host != null)
			{
				return ListWithItems.SelectedValue;
			}
			return string.Empty;
		}
		set
		{
			ListItemCollection items = ListWithItems.Items;
			for (int i = 0; i < items.Count; i = checked(i + 1))
			{
				ListItem listItem = items[i];
				if (string.Equals(listItem.Value, value, StringComparison.Ordinal))
				{
					if (!listItem.Selected)
					{
						ListWithItems.SelectedIndex = i;
						OnValueChanged();
					}
					break;
				}
			}
		}
	}

	protected SelectPropertyEditor(string controlId)
		: this(controlId, required: false)
	{
	}

	protected SelectPropertyEditor(string controlId, bool required)
		: base(controlId, required ? PropertyValidationType.Required : PropertyValidationType.None)
	{
	}

	protected abstract void AddListItems();

	protected override DropDownList CreateEditControl()
	{
		DropDownList dropDownList = new DropDownList();
		dropDownList.SelectedIndexChanged += delegate
		{
			OnValueChanged();
		};
		dropDownList.Width = Unit.Pixel(176);
		return dropDownList;
	}

	protected void EnsureItemsPopulated()
	{
		if (List.Items.Count == 0)
		{
			AddListItems();
			needsResort = true;
		}
		if (Sorted)
		{
			SortItems();
		}
	}

	protected override void OnPreRender()
	{
		base.OnPreRender();
		List.Enabled = ListWithItems.Items.Count != 0;
	}

	protected void Repopulate()
	{
		List.Items.Clear();
	}

	private void SortItems()
	{
		if (!needsResort)
		{
			return;
		}
		ListItemCollection items = List.Items;
		if (items.Count != 0)
		{
			List<ListItem> list = new List<ListItem>(items.Count);
			foreach (ListItem item in items)
			{
				list.Add(item);
			}
			list.Sort(ListItemComparer.Instance);
			items.Clear();
			foreach (ListItem item2 in list)
			{
				items.Add(item2);
			}
		}
		needsResort = false;
	}
}
