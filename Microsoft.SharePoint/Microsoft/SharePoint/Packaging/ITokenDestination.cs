using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001D7B RID: 7547
	internal interface ITokenDestination
	{
		// Token: 0x06012A55 RID: 76373
		void SetTokens(Dictionary<string, ITokenValue> tokens);
	}
}
