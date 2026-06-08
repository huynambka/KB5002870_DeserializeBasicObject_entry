using System.Collections.Generic;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

internal class ConsumerVisibility
{
	private string _webPartId;

	private List<string> _visibleProviderIds = new List<string>();

	private bool _isProvider;

	public List<string> VisibleProviderIds => _visibleProviderIds;

	public bool IsVisible => _visibleProviderIds.Count != 0;

	public string WebPartId => _webPartId;

	public bool IsProvider
	{
		get
		{
			return _isProvider;
		}
		set
		{
			_isProvider = value;
		}
	}

	public ConsumerVisibility(string consumerId)
	{
		_webPartId = consumerId;
	}

	public void AddVisibilityProvider(string providerId)
	{
		if (!_visibleProviderIds.Exists((string id) => providerId == id))
		{
			_visibleProviderIds.Add(providerId);
		}
	}

	public bool RemoveVisibilityProvider(string providerId)
	{
		return _visibleProviderIds.Remove(providerId);
	}
}
