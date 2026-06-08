using System;

namespace Microsoft.Office.Server.Search.EmailDigest.Common;

public class TenantCacheBase : IDisposable
{
	internal DelveIcon DelveIconCache { get; set; }

	internal string DelveUserPath { get; set; }

	public TenantCacheBase()
	{
		DelveIconCache = new DelveIcon();
	}

	public void Dispose()
	{
		if (DelveIconCache != null && DelveIconCache.Data != null)
		{
			DelveIconCache.Data.Dispose();
		}
	}
}
