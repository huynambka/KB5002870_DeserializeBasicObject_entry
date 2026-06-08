using System;
using System.Collections.Generic;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.DocumentManagement.Pages;

internal class ChoiceComparerWithDefaultGroup : IComparer<PickerItem>
{
	internal string m_default;

	public ChoiceComparerWithDefaultGroup(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			throw new ArgumentNullException("s");
		}
		m_default = s;
	}

	public int Compare(PickerItem c1, PickerItem c2)
	{
		if (c1 == c2)
		{
			return 0;
		}
		int num = string.Compare(c1.Group, c2.Group, StringComparison.OrdinalIgnoreCase);
		if (num != 0)
		{
			if (c1.Group == m_default)
			{
				return -1;
			}
			if (c2.Group == m_default)
			{
				return 1;
			}
			return num;
		}
		num = string.Compare(c1.Name, c2.Name, StringComparison.OrdinalIgnoreCase);
		if (num != 0)
		{
			return num;
		}
		num = string.Compare(c1.Id, c2.Id, StringComparison.OrdinalIgnoreCase);
		if (num != 0)
		{
			return num;
		}
		throw new ArgumentException("No two choices should have the same ID");
	}
}
