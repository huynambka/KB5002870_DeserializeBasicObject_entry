using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Microsoft.AnalysisServices.Common;

internal class AccessibleMenuStrip : MenuStrip
{
	protected override bool ProcessCmdKey(ref Message m, Keys keyData)
	{
		ToolStripItem toolStripItem = null;
		toolStripItem = GetSelectedItem();
		if (toolStripItem == null)
		{
			return base.ProcessCmdKey(ref m, keyData);
		}
		bool flag = false;
		switch (keyData)
		{
		case Keys.Right:
			flag = ProcessRightArrowKeyForSelectedItem(toolStripItem);
			break;
		case Keys.Down:
			flag = ProcessDownArrowKeyForSelectedItem(toolStripItem);
			break;
		case Keys.Up:
			flag = ProcessUpArrowKeyForSelectedItem(toolStripItem);
			break;
		case Keys.Tab:
			flag = ProcessTabKeyForSelectedItem(toolStripItem);
			break;
		case Keys.Tab | Keys.Shift:
			flag = ProcessShiftTabKeyForSelectedItem(toolStripItem);
			break;
		}
		if (!flag)
		{
			return base.ProcessCmdKey(ref m, keyData);
		}
		return true;
	}

	private bool IsLast(ToolStripItem selectedItem)
	{
		if (Items.Count > 0)
		{
			return selectedItem == Items[Items.Count - 1];
		}
		return false;
	}

	private bool IsFirst(ToolStripItem selectedItem)
	{
		if (Items.Count > 0)
		{
			return selectedItem == Items[0];
		}
		return false;
	}

	private ToolStripItem GetSelectedItem()
	{
		IEnumerable<ToolStripItem> source = from ToolStripItem item in Items
			where item.Selected
			select item;
		if (source.Count() == 0)
		{
			return null;
		}
		return source.First();
	}

	private bool ProcessTabKeyForSelectedItem(ToolStripItem selectedItem)
	{
		if (!IsLast(selectedItem) && selectedItem != null)
		{
			ToolStripItem nextItem = GetNextItem(selectedItem, ArrowDirection.Down);
			if (nextItem == null)
			{
				return false;
			}
			nextItem.Select();
			return true;
		}
		return false;
	}

	private bool ProcessShiftTabKeyForSelectedItem(ToolStripItem selectedItem)
	{
		if (!IsFirst(selectedItem) && selectedItem != null)
		{
			ToolStripItem nextItem = GetNextItem(selectedItem, ArrowDirection.Up);
			if (nextItem == null)
			{
				return false;
			}
			nextItem.Select();
			return true;
		}
		return false;
	}

	private bool ProcessUpArrowKeyForSelectedItem(ToolStripItem selectedItem)
	{
		if (!IsFirst(selectedItem))
		{
			ToolStripItem nextItem = GetNextItem(selectedItem, ArrowDirection.Up);
			if (nextItem == null)
			{
				return false;
			}
			nextItem.Select();
			return true;
		}
		return base.Parent.SelectNextControl(this, forward: false, tabStopOnly: true, nested: true, wrap: true);
	}

	private bool ProcessDownArrowKeyForSelectedItem(ToolStripItem selectedItem)
	{
		if (!IsLast(selectedItem))
		{
			ToolStripItem nextItem = GetNextItem(selectedItem, ArrowDirection.Down);
			if (nextItem == null)
			{
				return false;
			}
			nextItem.Select();
			return true;
		}
		return base.Parent.SelectNextControl(this, forward: true, tabStopOnly: true, nested: true, wrap: true);
	}

	private bool ProcessRightArrowKeyForSelectedItem(ToolStripItem selectedItem)
	{
		if (selectedItem is ToolStripSplitButton { HasDropDownItems: not false } toolStripSplitButton)
		{
			toolStripSplitButton.ShowDropDown();
			return true;
		}
		return false;
	}
}
