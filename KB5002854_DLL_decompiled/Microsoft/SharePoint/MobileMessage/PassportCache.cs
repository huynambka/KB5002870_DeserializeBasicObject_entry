using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.MobileMessage;

internal class PassportCache
{
	private SPVolatileCache<AccountInfo, ServiceInfo> m_Cache = new SPVolatileCache<AccountInfo, ServiceInfo>();

	internal PassportCache()
	{
	}

	internal bool TryGet(AccountInfo accountInfo, out string rawCookies, out string redirectedUrl)
	{
		rawCookies = string.Empty;
		redirectedUrl = string.Empty;
		ServiceInfo serviceInfo = m_Cache[accountInfo];
		if (serviceInfo != null)
		{
			rawCookies = serviceInfo.RawCookies;
			redirectedUrl = serviceInfo.RedirectedUrl;
			return true;
		}
		return false;
	}

	internal void Put(AccountInfo accountInfo, string rawCookies, string redirectedUrl)
	{
		m_Cache[accountInfo] = new ServiceInfo(rawCookies, redirectedUrl);
	}
}
