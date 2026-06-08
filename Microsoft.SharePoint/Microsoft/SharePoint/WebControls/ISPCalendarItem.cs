using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023B7 RID: 9143
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface ISPCalendarItem : IComparable
	{
		// Token: 0x17006B74 RID: 27508
		// (get) Token: 0x060166FD RID: 91901
		string DisplayFormUrl { get; }

		// Token: 0x17006B75 RID: 27509
		// (get) Token: 0x060166FE RID: 91902
		string Direction { get; }

		// Token: 0x17006B76 RID: 27510
		// (get) Token: 0x060166FF RID: 91903
		DateTime StartDate { get; }

		// Token: 0x17006B77 RID: 27511
		// (get) Token: 0x06016700 RID: 91904
		DateTime EndDate { get; }

		// Token: 0x17006B78 RID: 27512
		// (get) Token: 0x06016701 RID: 91905
		int CalendarType { get; }

		// Token: 0x17006B79 RID: 27513
		// (get) Token: 0x06016702 RID: 91906
		bool hasEndDate { get; }

		// Token: 0x17006B7A RID: 27514
		// (get) Token: 0x06016703 RID: 91907
		bool IsAllDayEvent { get; }

		// Token: 0x17006B7B RID: 27515
		// (get) Token: 0x06016704 RID: 91908
		bool IsRecurrence { get; }

		// Token: 0x17006B7C RID: 27516
		// (get) Token: 0x06016705 RID: 91909
		bool IsRecurrenceException { get; }

		// Token: 0x17006B7D RID: 27517
		// (get) Token: 0x06016706 RID: 91910
		string ItemID { get; }

		// Token: 0x17006B7E RID: 27518
		// (get) Token: 0x06016707 RID: 91911
		string Title { get; }

		// Token: 0x17006B7F RID: 27519
		// (get) Token: 0x06016708 RID: 91912
		string Description { get; }

		// Token: 0x17006B80 RID: 27520
		// (get) Token: 0x06016709 RID: 91913
		string Location { get; }

		// Token: 0x17006B81 RID: 27521
		// (get) Token: 0x0601670A RID: 91914
		string WorkSpaceLink { get; }

		// Token: 0x17006B82 RID: 27522
		// (get) Token: 0x0601670B RID: 91915
		string BackgroundColorClassName { get; }
	}
}
