using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023AF RID: 9135
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface ISPCalendarSettings
	{
		// Token: 0x17006B22 RID: 27426
		// (get) Token: 0x06016668 RID: 91752
		// (set) Token: 0x06016669 RID: 91753
		string ViewName { get; set; }

		// Token: 0x17006B23 RID: 27427
		// (get) Token: 0x0601666A RID: 91754
		// (set) Token: 0x0601666B RID: 91755
		string SelectedDate { get; set; }

		// Token: 0x17006B24 RID: 27428
		// (get) Token: 0x0601666C RID: 91756
		// (set) Token: 0x0601666D RID: 91757
		string NewItemFormUrl { get; set; }

		// Token: 0x17006B25 RID: 27429
		// (get) Token: 0x0601666E RID: 91758
		// (set) Token: 0x0601666F RID: 91759
		string EditItemFormUrl { get; set; }

		// Token: 0x17006B26 RID: 27430
		// (get) Token: 0x06016670 RID: 91760
		// (set) Token: 0x06016671 RID: 91761
		string DisplayItemFormUrl { get; set; }

		// Token: 0x17006B27 RID: 27431
		// (get) Token: 0x06016672 RID: 91762
		int LocaleId { get; }

		// Token: 0x17006B28 RID: 27432
		// (get) Token: 0x06016673 RID: 91763
		SPCalendarType CalendarType { get; }

		// Token: 0x17006B29 RID: 27433
		// (get) Token: 0x06016674 RID: 91764
		SPCalendarType AlternateCalendarType { get; }

		// Token: 0x17006B2A RID: 27434
		// (get) Token: 0x06016675 RID: 91765
		bool Time24 { get; }

		// Token: 0x17006B2B RID: 27435
		// (get) Token: 0x06016676 RID: 91766
		int FirstDayOfWeek { get; }

		// Token: 0x17006B2C RID: 27436
		// (get) Token: 0x06016677 RID: 91767
		string WorkWeek { get; }

		// Token: 0x17006B2D RID: 27437
		// (get) Token: 0x06016678 RID: 91768
		int HijriAdjustment { get; }

		// Token: 0x17006B2E RID: 27438
		// (get) Token: 0x06016679 RID: 91769
		TimeSpan TimeZoneSpan { get; }

		// Token: 0x17006B2F RID: 27439
		// (get) Token: 0x0601667A RID: 91770
		short WorkDayStartHour { get; }

		// Token: 0x17006B30 RID: 27440
		// (get) Token: 0x0601667B RID: 91771
		short WorkDayEndHour { get; }
	}
}
