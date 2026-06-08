using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint.WebControls;

internal class TextAsNumberChoiceComparer : IComparer<PickerItem>
{
	public int Compare(PickerItem o1, PickerItem o2)
	{
		string name = o1.Name;
		string name2 = o2.Name;
		int num = int.Parse(name, CultureInfo.InvariantCulture);
		int value = int.Parse(name2, CultureInfo.InvariantCulture);
		return num.CompareTo(value);
	}
}
