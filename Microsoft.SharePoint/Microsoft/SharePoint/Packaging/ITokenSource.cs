using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001D7C RID: 7548
	internal interface ITokenSource
	{
		// Token: 0x06012A56 RID: 76374
		Dictionary<string, ITokenValue> GetTokens();
	}
}
