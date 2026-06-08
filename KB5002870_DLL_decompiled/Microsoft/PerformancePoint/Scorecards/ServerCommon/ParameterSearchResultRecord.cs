using System;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon;

[Serializable]
public sealed class ParameterSearchResultRecord
{
	private string _resultNodes;

	private string _ancestors;

	public string ResultNodes
	{
		get
		{
			return _resultNodes;
		}
		set
		{
			_resultNodes = value;
		}
	}

	public string Ancestors
	{
		get
		{
			return _ancestors;
		}
		set
		{
			_ancestors = value;
		}
	}

	public ParameterSearchResultRecord()
	{
	}

	public ParameterSearchResultRecord(string resultNodes, string ancestors)
	{
		_resultNodes = resultNodes;
		_ancestors = ancestors;
	}
}
