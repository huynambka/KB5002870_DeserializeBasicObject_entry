using System;
using System.Collections.Generic;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TransformConditionalVisibilityRecord
{
	private bool _isDefined;

	private string _providerParameterDisplayName;

	private string _providerParameterName;

	private List<string> _visibilitySelections;

	private bool _isDefaultVisibility;

	public bool IsDefined
	{
		get
		{
			return _isDefined;
		}
		set
		{
			_isDefined = value;
		}
	}

	public string ProviderParameterDisplayName
	{
		get
		{
			if (string.IsNullOrEmpty(_providerParameterDisplayName))
			{
				return _providerParameterName;
			}
			return _providerParameterDisplayName;
		}
		set
		{
			_providerParameterDisplayName = value;
		}
	}

	public string ProviderParameterName
	{
		get
		{
			return _providerParameterName;
		}
		set
		{
			_providerParameterName = value;
		}
	}

	public List<string> VisibilitySelections
	{
		get
		{
			if (_visibilitySelections == null)
			{
				_visibilitySelections = new List<string>();
			}
			return _visibilitySelections;
		}
	}

	public bool IsDefaultVisibility
	{
		get
		{
			return _isDefaultVisibility;
		}
		set
		{
			_isDefaultVisibility = value;
		}
	}

	public bool IsValid()
	{
		if (_isDefined)
		{
			if (string.IsNullOrEmpty(_providerParameterName))
			{
				return false;
			}
			if (!_isDefaultVisibility && _visibilitySelections == null)
			{
				return false;
			}
		}
		return true;
	}
}
