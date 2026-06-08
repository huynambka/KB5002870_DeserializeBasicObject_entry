using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001190 RID: 4496
	[Obsolete("Use V3 style events")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface IListEventSink
	{
		// Token: 0x0600B520 RID: 46368
		void OnEvent(SPListEvent listEvent);
	}
}
