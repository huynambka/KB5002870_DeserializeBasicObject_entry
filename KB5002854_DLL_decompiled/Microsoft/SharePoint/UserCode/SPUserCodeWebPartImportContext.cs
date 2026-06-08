using System;

namespace Microsoft.SharePoint.UserCode;

[Serializable]
internal sealed class SPUserCodeWebPartImportContext : SPUserCodeWebPartWrapperContext
{
	internal byte _scope;

	internal string _webPartXml;

	internal SPUserCodeWebPartImportContext(string pageUrl, bool isAppWeb)
		: base(pageUrl, isAppWeb)
	{
	}
}
