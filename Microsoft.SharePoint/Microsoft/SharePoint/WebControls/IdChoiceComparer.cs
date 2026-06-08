using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022B8 RID: 8888
	internal class IdChoiceComparer : IComparer<PickerItem>
	{
		// Token: 0x06015D15 RID: 89365 RVA: 0x0085C59C File Offset: 0x0085A79C
		public int Compare(PickerItem o1, PickerItem o2)
		{
			string id = o1.Id;
			string id2 = o2.Id;
			int num = int.Parse(id, CultureInfo.InvariantCulture);
			int num2 = int.Parse(id2, CultureInfo.InvariantCulture);
			return num.CompareTo(num2);
		}
	}
}
