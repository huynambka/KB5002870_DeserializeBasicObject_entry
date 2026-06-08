using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020013B5 RID: 5045
	internal interface IAlertDeleteHandler
	{
		// Token: 0x0600C9CE RID: 51662
		bool PreDelete(SPAlert alert, SPWeb web);
	}
}
