using System;

namespace Microsoft.SharePoint.Lifecycle
{
	// Token: 0x020006D5 RID: 1749
	internal interface IFinalDeploy
	{
		// Token: 0x0600447C RID: 17532
		void FinalDeploy();

		// Token: 0x0600447D RID: 17533
		void FinalRollback();
	}
}
