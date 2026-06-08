using System;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F6A RID: 8042
	[Serializable]
	internal sealed class SPUserCodeWebPartRenderInDesignerContext : SPUserCodeWebPartWrapperContext
	{
		// Token: 0x06013DCC RID: 81356 RVA: 0x007B25FF File Offset: 0x007B07FF
		internal SPUserCodeWebPartRenderInDesignerContext(string pageUrl, bool isAppWeb)
			: base(pageUrl, isAppWeb)
		{
		}

		// Token: 0x0400D00E RID: 53262
		internal WebPartPageData WebPartPageData;

		// Token: 0x0400D00F RID: 53263
		internal string ServerRelativeUrl;
	}
}
