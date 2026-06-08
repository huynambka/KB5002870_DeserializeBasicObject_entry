using System;
using System.Collections.Generic;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

internal class ChoiceComparerWithDefaultGroup : IComparer<PickerItem>
{
	internal string m_default;

	internal bool m_allowDuplicates;

	public ChoiceComparerWithDefaultGroup(string s)
	{
		if (s == null)
		{
			throw new ArgumentNullException();
		}
		m_default = s;
	}

	internal ChoiceComparerWithDefaultGroup(string s, bool allowDuplicates)
		: this(s)
	{
		m_allowDuplicates = allowDuplicates;
	}

	public int Compare(PickerItem c1, PickerItem c2)
	{
		if (c1 == c2)
		{
			return 0;
		}
		int num = c1.Group.CompareTo(c2.Group);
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
		num = c1.Name.CompareTo(c2.Name);
		if (num != 0)
		{
			return num;
		}
		num = c1.Id.CompareTo(c2.Id);
		if (num != 0)
		{
			return num;
		}
		if (!m_allowDuplicates)
		{
			throw new ArgumentException("No two choices should have the same ID");
		}
		return 0;
	}
}
