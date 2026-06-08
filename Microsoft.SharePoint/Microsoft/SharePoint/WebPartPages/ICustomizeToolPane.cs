using System;
using System.Security.Permissions;
using System.Web;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E84 RID: 11908
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public interface ICustomizeToolPane
	{
		// Token: 0x0601CCE9 RID: 117993
		bool ShowZoneIdentification();

		// Token: 0x17009567 RID: 38247
		// (get) Token: 0x0601CCEA RID: 117994
		string ToolPaneTemplate { get; }

		// Token: 0x0601CCEB RID: 117995
		void CreateToolPaneControls(ToolPane toolpane);
	}
}
