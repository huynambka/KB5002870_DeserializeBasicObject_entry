using System;

namespace Microsoft.SharePoint.UserCode;

[Serializable]
internal sealed class SPUserCodeWebPartSerializePropertiesContext : SPUserCodeWebPartWrapperContext
{
	internal SPUserCodeWebPartSerializePropertiesContext(string pageUrl, bool isAppWeb)
		: base(pageUrl, isAppWeb)
	{
	}
}
