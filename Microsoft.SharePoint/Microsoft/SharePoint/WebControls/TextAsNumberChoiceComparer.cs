using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022B7 RID: 8887
	internal class TextAsNumberChoiceComparer : IComparer<PickerItem>
	{
		// Token: 0x06015D13 RID: 89363 RVA: 0x0085C558 File Offset: 0x0085A758
		public int Compare(PickerItem o1, PickerItem o2)
		{
			string name = o1.Name;
			string name2 = o2.Name;
			int num = int.Parse(name, CultureInfo.InvariantCulture);
			int num2 = int.Parse(name2, CultureInfo.InvariantCulture);
			return num.CompareTo(num2);
		}
	}
}
