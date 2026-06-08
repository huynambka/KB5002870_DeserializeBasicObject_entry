using System;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.Util;

internal class AllowUnsafeUpdatesOnSite : IDisposable
{
	private SPSite _web;

	private bool _originalAllowUnsafeUpdates;

	private bool _allowUnsafeUpdatesChanged;

	internal AllowUnsafeUpdatesOnSite(SPSite web, bool allowUnsafeUpdates)
	{
		if (allowUnsafeUpdates != web.AllowUnsafeUpdates)
		{
			_web = web;
			_originalAllowUnsafeUpdates = web.AllowUnsafeUpdates;
			_allowUnsafeUpdatesChanged = true;
			web.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
	}

	void IDisposable.Dispose()
	{
		if (_allowUnsafeUpdatesChanged)
		{
			_web.AllowUnsafeUpdates = _originalAllowUnsafeUpdates;
		}
	}
}
