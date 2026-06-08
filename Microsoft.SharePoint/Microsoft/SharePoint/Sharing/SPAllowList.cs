using System;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E75 RID: 7797
	internal class SPAllowList : SPAllowDenyList
	{
		// Token: 0x17005D32 RID: 23858
		// (get) Token: 0x060133E1 RID: 78817 RVA: 0x00763EF1 File Offset: 0x007620F1
		internal override SPAllowDenyItemType ListType
		{
			get
			{
				return SPAllowDenyItemType.Allow;
			}
		}
	}
}
