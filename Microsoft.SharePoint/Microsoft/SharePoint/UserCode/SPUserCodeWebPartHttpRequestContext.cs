using System;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F66 RID: 8038
	[Serializable]
	internal sealed class SPUserCodeWebPartHttpRequestContext : SPUserCodeWebPartWrapperContext
	{
		// Token: 0x06013DC4 RID: 81348 RVA: 0x007B25BB File Offset: 0x007B07BB
		internal SPUserCodeWebPartHttpRequestContext(string pageUrl, bool isAppWeb)
			: base(pageUrl, isAppWeb)
		{
		}

		// Token: 0x0400CFFC RID: 53244
		internal WebPartPageData _webPartPageData;
	}
}
