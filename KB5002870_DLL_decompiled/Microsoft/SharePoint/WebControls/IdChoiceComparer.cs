using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint.WebControls;

internal class IdChoiceComparer : IComparer<PickerItem>
{
	public int Compare(PickerItem o1, PickerItem o2)
	{
		string id = o1.Id;
		string id2 = o2.Id;
		int num = int.Parse(id, CultureInfo.InvariantCulture);
		int value = int.Parse(id2, CultureInfo.InvariantCulture);
		return num.CompareTo(value);
	}
}
