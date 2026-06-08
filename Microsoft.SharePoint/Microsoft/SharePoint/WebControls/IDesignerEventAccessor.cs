using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000D8B RID: 3467
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface IDesignerEventAccessor
	{
		// Token: 0x060095AD RID: 38317
		void OnDesignerLoad(EventArgs e);

		// Token: 0x060095AE RID: 38318
		void OnDesignerPreRender(EventArgs e);
	}
}
