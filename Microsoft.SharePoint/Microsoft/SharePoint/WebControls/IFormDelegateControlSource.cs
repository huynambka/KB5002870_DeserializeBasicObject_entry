using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02001CBE RID: 7358
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface IFormDelegateControlSource
	{
		// Token: 0x0601239A RID: 74650
		void OnFormInit(object objOfInterest);

		// Token: 0x0601239B RID: 74651
		void OnFormSave(object objOfInterest);
	}
}
