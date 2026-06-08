using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Microsoft.AnalysisServices.Common.Utils;

internal class AccessiblePropertyGrid : PropertyGrid
{
	private const int indexPropertyGridView = 2;

	private const int indexGridViewEdit = 1;

	private const string namePropertyGridView = "PropertyGridView";

	private const string nameGridViewEdit = "GridViewEdit";

	private Form parent;

	public AccessiblePropertyGrid(Form form)
	{
		if (form == null)
		{
			throw new ArgumentException("form");
		}
		parent = form;
		InitEvents();
	}

	public AccessiblePropertyGrid()
	{
	}

	public void SetParent(Form form)
	{
		if (form == null)
		{
			throw new ArgumentException("form");
		}
		parent = form;
		InitEvents();
	}

	private void InitEvents()
	{
		if (parent != null)
		{
			parent.KeyPreview = true;
			parent.KeyDown += HandleKeyDown;
			base.SelectedGridItemChanged += HandleSelectionChanged;
		}
	}

	private void HandleKeyDown(object sender, KeyEventArgs e)
	{
		bool flag = e.KeyCode == Keys.Up;
		bool flag2 = e.KeyCode == Keys.Down;
		if (!base.ContainsFocus || e.Alt || (!flag && !flag2))
		{
			return;
		}
		GridItem selectedGridItem = base.SelectedGridItem;
		GridItem gridItem = null;
		if (selectedGridItem == null)
		{
			return;
		}
		if (flag)
		{
			gridItem = PreviousItem(selectedGridItem);
		}
		if (flag2)
		{
			gridItem = NextItem(selectedGridItem);
		}
		if (gridItem != null)
		{
			try
			{
				base.SelectedGridItem = gridItem;
			}
			catch (ArgumentException ex)
			{
				HandleException(ex, "had propertyGrid changed or gridItems are not populated as expected?");
			}
			e.Handled = true;
			e.SuppressKeyPress = true;
		}
	}

	private GridItem PreviousItem(GridItem item)
	{
		List<GridItem> allItems = GetAllItems(item);
		int num = allItems.IndexOf(item);
		if (num < 1)
		{
			return null;
		}
		return allItems[num - 1];
	}

	private GridItem NextItem(GridItem item)
	{
		List<GridItem> allItems = GetAllItems(item);
		int num = allItems.IndexOf(item);
		int num2 = num + 1;
		if (num2 >= allItems.Count)
		{
			return null;
		}
		return allItems[num2];
	}

	private List<GridItem> GetAllItems(GridItem item)
	{
		GridItem gridItem = item;
		while (gridItem.GridItemType != GridItemType.Root)
		{
			gridItem = gridItem.Parent;
		}
		List<GridItem> list = new List<GridItem>();
		FindItems(gridItem, list);
		return list;
	}

	private bool ShouldAddChildren(GridItem item)
	{
		if (item.GridItemType == GridItemType.Property)
		{
			return false;
		}
		return item.Expanded;
	}

	private void FindItems(GridItem item, List<GridItem> items)
	{
		if (item.GridItemType != GridItemType.Root)
		{
			items.Add(item);
		}
		if (!ShouldAddChildren(item))
		{
			return;
		}
		foreach (GridItem gridItem in item.GridItems)
		{
			FindItems(gridItem, items);
		}
	}

	private void HandleSelectionChanged(object sender, SelectedGridItemChangedEventArgs e)
	{
		try
		{
			_ = e.OldSelection;
			GridItem newSelection = e.NewSelection;
			if (newSelection != null && newSelection.GridItemType == GridItemType.Property)
			{
				ControlCollection controls = base.Controls;
				if (controls != null && controls.Count > 2 && controls[2].Controls != null && controls[2].Controls.Count > 1)
				{
					controls[2].Controls[1].Focus();
				}
			}
		}
		catch (Exception ex)
		{
			HandleException(ex, "something is wrong when property selection change to set focus, did propertyGrid change? ");
		}
	}

	private static void HandleException(Exception ex, string message)
	{
		if (ex != null)
		{
			string.IsNullOrEmpty(message);
		}
	}

	private void InitializeComponent()
	{
		base.ResumeLayout(false);
	}
}
