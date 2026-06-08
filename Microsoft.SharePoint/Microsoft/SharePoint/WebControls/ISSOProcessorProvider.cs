using System;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002388 RID: 9096
	internal interface ISSOProcessorProvider
	{
		// Token: 0x06016448 RID: 91208
		bool ProcessSSO(ref string domainName, ref string userName, ref string password);
	}
}
