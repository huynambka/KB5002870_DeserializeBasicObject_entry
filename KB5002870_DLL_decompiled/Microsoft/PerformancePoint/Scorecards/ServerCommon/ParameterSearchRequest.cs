using System;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon;

[Serializable]
public class ParameterSearchRequest
{
	private string _parameterLocation;

	private string _searchTerm;

	public string ParameterLocation
	{
		get
		{
			return _parameterLocation;
		}
		set
		{
			_parameterLocation = value;
		}
	}

	public string SearchTerm
	{
		get
		{
			return _searchTerm;
		}
		set
		{
			_searchTerm = value;
		}
	}
}
