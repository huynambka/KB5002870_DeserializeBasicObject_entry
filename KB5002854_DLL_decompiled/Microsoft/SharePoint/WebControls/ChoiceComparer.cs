using System.Collections.Generic;

namespace Microsoft.SharePoint.WebControls;

internal class ChoiceComparer : IComparer<PickerItem>
{
	public int Compare(PickerItem c1, PickerItem c2)
	{
		if (c1 == c2)
		{
			return 0;
		}
		int num = c1.Group.CompareTo(c2.Group);
		if (num != 0)
		{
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
		return 0;
	}
}
