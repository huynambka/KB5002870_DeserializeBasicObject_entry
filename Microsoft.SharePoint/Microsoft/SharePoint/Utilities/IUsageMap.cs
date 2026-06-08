using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001F37 RID: 7991
	internal interface IUsageMap
	{
		// Token: 0x06013CB1 RID: 81073
		void Add(string item);

		// Token: 0x06013CB2 RID: 81074
		int ChooseItem(string item, int itemsCount);
	}
}
