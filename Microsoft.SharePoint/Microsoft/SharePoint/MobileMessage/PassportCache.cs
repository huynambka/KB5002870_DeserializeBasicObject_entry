using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x02001578 RID: 5496
	internal class PassportCache
	{
		// Token: 0x0600E0C7 RID: 57543 RVA: 0x0058B6F8 File Offset: 0x005898F8
		internal PassportCache()
		{
		}

		// Token: 0x0600E0C8 RID: 57544 RVA: 0x0058B70C File Offset: 0x0058990C
		internal bool TryGet(AccountInfo accountInfo, out string rawCookies, out string redirectedUrl)
		{
			rawCookies = string.Empty;
			redirectedUrl = string.Empty;
			ServiceInfo serviceInfo = this.m_Cache[accountInfo];
			if (serviceInfo != null)
			{
				rawCookies = serviceInfo.RawCookies;
				redirectedUrl = serviceInfo.RedirectedUrl;
				return true;
			}
			return false;
		}

		// Token: 0x0600E0C9 RID: 57545 RVA: 0x0058B74A File Offset: 0x0058994A
		internal void Put(AccountInfo accountInfo, string rawCookies, string redirectedUrl)
		{
			this.m_Cache[accountInfo] = new ServiceInfo(rawCookies, redirectedUrl);
		}

		// Token: 0x04008D61 RID: 36193
		private SPVolatileCache<AccountInfo, ServiceInfo> m_Cache = new SPVolatileCache<AccountInfo, ServiceInfo>();
	}
}
