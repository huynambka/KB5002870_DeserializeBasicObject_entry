using System;
using System.Text;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public sealed class DecompQueryParameters
{
	private string _sortType;

	private string _clientState;

	public string SortType
	{
		get
		{
			return _sortType;
		}
		set
		{
			_sortType = value;
		}
	}

	public string ClientState
	{
		get
		{
			return _clientState;
		}
		set
		{
			_clientState = value;
		}
	}

	public void Validate()
	{
	}

	public string GetCacheKeyString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("qp-st:");
		if (_sortType != null)
		{
			stringBuilder.Append(_sortType.ToUpperInvariant());
		}
		else
		{
			stringBuilder.Append("null");
		}
		stringBuilder.Append("qp-cs:");
		if (_clientState != null)
		{
			stringBuilder.Append(_clientState.ToUpperInvariant());
		}
		else
		{
			stringBuilder.Append("null");
		}
		return stringBuilder.ToString();
	}
}
