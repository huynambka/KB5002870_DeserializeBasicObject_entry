using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002300 RID: 8960
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface IRibbonCommand
	{
		// Token: 0x17006901 RID: 26881
		// (get) Token: 0x06016019 RID: 90137
		string Id { get; }

		// Token: 0x17006902 RID: 26882
		// (get) Token: 0x0601601A RID: 90138
		string HandlerStatement { get; }

		// Token: 0x17006903 RID: 26883
		// (get) Token: 0x0601601B RID: 90139
		string EnabledStatement { get; }
	}
}
