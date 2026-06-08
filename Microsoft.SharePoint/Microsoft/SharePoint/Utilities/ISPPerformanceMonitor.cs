using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02000AF0 RID: 2800
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface ISPPerformanceMonitor
	{
		// Token: 0x1700231B RID: 8987
		// (get) Token: 0x0600789B RID: 30875
		string Name { get; }

		// Token: 0x1700231C RID: 8988
		// (get) Token: 0x0600789C RID: 30876
		string Description { get; }

		// Token: 0x1700231D RID: 8989
		// (get) Token: 0x0600789D RID: 30877
		object Value { get; }

		// Token: 0x1700231E RID: 8990
		// (get) Token: 0x0600789E RID: 30878
		bool ValueIsExcessive { get; }

		// Token: 0x0600789F RID: 30879
		string RenderValueForWeb();
	}
}
