using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023DE RID: 9182
	internal class ChoiceComparer : IComparer<PickerItem>
	{
		// Token: 0x060168F7 RID: 92407 RVA: 0x008A0E54 File Offset: 0x0089F054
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
}
