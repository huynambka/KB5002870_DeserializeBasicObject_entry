using System;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPDiscoveryActionsCacheWrapper : IDisposable
{
	private SPFileUrlRedirectManager _spFileUrlRedirectManager;

	internal bool ShouldInvalidateCache { get; set; }

	internal SPDiscoveryActionsCacheWrapper(SPFileUrlRedirectManager spFileUrlRedirectManager)
	{
		if (!(spFileUrlRedirectManager == null))
		{
			_spFileUrlRedirectManager = spFileUrlRedirectManager;
			ShouldInvalidateCache = true;
			_ = _spFileUrlRedirectManager.DiscoveryServerToActionsMap.Count;
		}
	}

	public void Dispose()
	{
		if (!(_spFileUrlRedirectManager == null))
		{
			if (ShouldInvalidateCache)
			{
				_spFileUrlRedirectManager.InvalidateCachedActions();
			}
			_spFileUrlRedirectManager = null;
		}
	}
}
