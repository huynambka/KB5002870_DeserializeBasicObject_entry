using System;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal class SuppressAccessDeniedRedirectInScope : IDisposable
{
	private bool originalCatchAccessDeniedSetting;

	private bool disposed;

	public SuppressAccessDeniedRedirectInScope()
	{
		originalCatchAccessDeniedSetting = SPSecurity.CatchAccessDeniedException;
		SPSecurity.CatchAccessDeniedException = false;
	}

	public void Dispose()
	{
		if (!disposed)
		{
			disposed = true;
			SPSecurity.CatchAccessDeniedException = originalCatchAccessDeniedSetting;
		}
	}
}
