using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002F23 RID: 12067
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface ITimelineDataProvider
	{
		// Token: 0x170096C2 RID: 38594
		// (get) Token: 0x0601D2D0 RID: 119504
		string JSDataSourceId { get; }

		// Token: 0x170096C3 RID: 38595
		// (get) Token: 0x0601D2D1 RID: 119505
		string DependantJSFileName { get; }

		// Token: 0x170096C4 RID: 38596
		// (get) Token: 0x0601D2D2 RID: 119506
		string DependantJSType { get; }

		// Token: 0x170096C5 RID: 38597
		// (get) Token: 0x0601D2D3 RID: 119507
		string TimelineType { get; }

		// Token: 0x170096C6 RID: 38598
		// (get) Token: 0x0601D2D4 RID: 119508
		string TimelineDataProviderStartupScript { get; }

		// Token: 0x170096C7 RID: 38599
		// (get) Token: 0x0601D2D5 RID: 119509
		int TimelineMinHeight { get; }
	}
}
