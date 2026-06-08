using System;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F68 RID: 8040
	[Serializable]
	internal sealed class SPUserCodeWebPartImportContext : SPUserCodeWebPartWrapperContext
	{
		// Token: 0x06013DC8 RID: 81352 RVA: 0x007B25DD File Offset: 0x007B07DD
		internal SPUserCodeWebPartImportContext(string pageUrl, bool isAppWeb)
			: base(pageUrl, isAppWeb)
		{
		}

		// Token: 0x0400D008 RID: 53256
		internal byte _scope;

		// Token: 0x0400D009 RID: 53257
		internal string _webPartXml;
	}
}
