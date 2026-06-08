using System;

namespace Microsoft.SharePoint.UserCode;

[Serializable]
internal sealed class SPUserCodeWebPartRenderInDesignerContext : SPUserCodeWebPartWrapperContext
{
	internal WebPartPageData WebPartPageData;

	internal string ServerRelativeUrl;

	internal SPUserCodeWebPartRenderInDesignerContext(string pageUrl, bool isAppWeb)
		: base(pageUrl, isAppWeb)
	{
	}
}
