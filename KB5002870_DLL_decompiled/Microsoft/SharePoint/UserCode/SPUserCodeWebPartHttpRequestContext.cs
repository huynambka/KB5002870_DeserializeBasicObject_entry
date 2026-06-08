using System;

namespace Microsoft.SharePoint.UserCode;

[Serializable]
internal sealed class SPUserCodeWebPartHttpRequestContext : SPUserCodeWebPartWrapperContext
{
	internal WebPartPageData _webPartPageData;

	internal SPUserCodeWebPartHttpRequestContext(string pageUrl, bool isAppWeb)
		: base(pageUrl, isAppWeb)
	{
	}
}
