using System;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F6C RID: 8044
	[Serializable]
	internal sealed class SPUserCodeWebPartSerializePropertiesContext : SPUserCodeWebPartWrapperContext
	{
		// Token: 0x06013DCE RID: 81358 RVA: 0x007B2611 File Offset: 0x007B0811
		internal SPUserCodeWebPartSerializePropertiesContext(string pageUrl, bool isAppWeb)
			: base(pageUrl, isAppWeb)
		{
		}
	}
}
