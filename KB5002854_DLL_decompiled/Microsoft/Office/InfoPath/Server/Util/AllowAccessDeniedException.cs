using System;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.Util;

internal class AllowAccessDeniedException : IDisposable
{
	private bool _originalValue;

	private bool _valueChanged;

	internal AllowAccessDeniedException(bool allowAccessDenied)
	{
		if (!PartialTrustExecutorHelper.IsPartialTrustAppDomain)
		{
			SetCatchAccessDeniedException(allowAccessDenied);
		}
	}

	private void SetCatchAccessDeniedException(bool allowAccessDenied)
	{
		if (allowAccessDenied != !SPSecurity.CatchAccessDeniedException)
		{
			_originalValue = SPSecurity.CatchAccessDeniedException;
			_valueChanged = true;
			SPSecurity.CatchAccessDeniedException = !allowAccessDenied;
		}
	}

	void IDisposable.Dispose()
	{
		if (!PartialTrustExecutorHelper.IsPartialTrustAppDomain)
		{
			RestoreCatchAccessDeniedException();
		}
	}

	private void RestoreCatchAccessDeniedException()
	{
		if (_valueChanged)
		{
			SPSecurity.CatchAccessDeniedException = _originalValue;
		}
	}
}
