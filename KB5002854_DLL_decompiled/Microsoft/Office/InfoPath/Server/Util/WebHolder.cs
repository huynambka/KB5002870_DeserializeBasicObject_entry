using System;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.Util;

internal class WebHolder : IDisposable
{
	private SPWeb _web;

	private bool _needDispose;

	internal SPWeb Web => _web;

	internal WebHolder()
	{
	}

	internal void Query(string absoluteUrl, bool impersonatedIdentity)
	{
		Dispose();
		if (impersonatedIdentity)
		{
			DataAdapterUtil.RunWithoutHttpContext(delegate
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Expected O, but got Unknown
				SPSite val = new SPSite(absoluteUrl);
				_web = val.OpenWeb();
				_needDispose = true;
			});
		}
		else
		{
			_web = SiteAndWebCache.Fetch().EnsureWeb(absoluteUrl);
			_needDispose = false;
		}
	}

	public void Dispose()
	{
		if (_needDispose)
		{
			_web.Dispose();
			_needDispose = false;
		}
		_web = null;
	}
}
