using System;

namespace Microsoft.SharePoint.Applications.GroupBoard
{
	// Token: 0x020034DA RID: 13530
	internal interface ITimeCard
	{
		// Token: 0x0601F8CB RID: 129227
		SPItem GetItem(DateTime date);

		// Token: 0x0601F8CC RID: 129228
		SPItem CreateItem(DateTime date);

		// Token: 0x0601F8CD RID: 129229
		bool ItemCreated(DateTime date);

		// Token: 0x0601F8CE RID: 129230
		void Setup();

		// Token: 0x1700A23B RID: 41531
		// (get) Token: 0x0601F8CF RID: 129231
		string Now { get; }

		// Token: 0x0601F8D0 RID: 129232
		bool IsHoliday(DateTime date);

		// Token: 0x1700A23C RID: 41532
		// (get) Token: 0x0601F8D1 RID: 129233
		string DefaultBreakTime { get; }

		// Token: 0x1700A23D RID: 41533
		// (get) Token: 0x0601F8D2 RID: 129234
		string DefaultViewUrl { get; }

		// Token: 0x0601F8D3 RID: 129235
		bool DoesUserHavePermission();
	}
}
