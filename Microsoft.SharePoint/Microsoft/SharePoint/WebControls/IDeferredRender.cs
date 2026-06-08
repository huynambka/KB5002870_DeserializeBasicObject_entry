using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020012F0 RID: 4848
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface IDeferredRender
	{
		// Token: 0x0600BFC0 RID: 49088
		void PostRender(HtmlTextWriter writer);

		// Token: 0x1700398F RID: 14735
		// (get) Token: 0x0600BFC1 RID: 49089
		DeferredRenderPriority Priority { get; }
	}
}
