using System;
using System.Collections.Specialized;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Navigation
{
	// Token: 0x02001D27 RID: 7463
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public interface IEditableSiteMapProvider
	{
		// Token: 0x170059A3 RID: 22947
		// (get) Token: 0x0601275D RID: 75613
		bool IsEditable { get; }

		// Token: 0x170059A4 RID: 22948
		// (get) Token: 0x0601275E RID: 75614
		string EditLinksAlternateAction { get; }

		// Token: 0x170059A5 RID: 22949
		// (get) Token: 0x0601275F RID: 75615
		int MaximumSupportedNodeDepth { get; }

		// Token: 0x06012760 RID: 75616
		EditableAspMenuState GetMenuState(string startingNodeKey, int maximumDepth, StringCollection customProperties);

		// Token: 0x06012761 RID: 75617
		void SaveUpdatedMenuState(EditableAspMenuState newState);
	}
}
