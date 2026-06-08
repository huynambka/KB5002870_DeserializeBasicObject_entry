using System;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E76 RID: 7798
	internal class SPDenyList : SPAllowDenyList
	{
		// Token: 0x17005D33 RID: 23859
		// (get) Token: 0x060133E3 RID: 78819 RVA: 0x00763EFC File Offset: 0x007620FC
		internal override SPAllowDenyItemType ListType
		{
			get
			{
				return SPAllowDenyItemType.Deny;
			}
		}
	}
}
