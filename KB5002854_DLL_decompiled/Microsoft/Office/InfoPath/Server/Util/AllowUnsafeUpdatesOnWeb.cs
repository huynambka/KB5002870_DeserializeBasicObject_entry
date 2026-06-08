using System;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.Util;

internal class AllowUnsafeUpdatesOnWeb : IDisposable
{
	private SPWeb _web;

	private bool _originalAllowUnsafeUpdates;

	private bool _allowUnsafeUpdatesChanged;

	internal AllowUnsafeUpdatesOnWeb(SPWeb web, bool allowUnsafeUpdates)
	{
		Canary.CheckCanaryPassedValidation();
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
		GC.SuppressFinalize(this);
	}
}
