using System;
using System.Collections.Generic;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public sealed class DecompRenderResultRecord
{
	private string _measureCaption;

	private string _measureUniqueName;

	private bool _measureIsAdditive;

	private readonly List<DecompRenderResultLevel> _levels;

	private string _navigationContext;

	private string _errorMsg;

	private string _errorDetails;

	public List<DecompRenderResultLevel> Levels => _levels;

	public string MeasureCaption
	{
		get
		{
			return _measureCaption;
		}
		set
		{
			_measureCaption = value;
		}
	}

	public string MeasureUniqueName
	{
		get
		{
			return _measureUniqueName;
		}
		set
		{
			_measureUniqueName = value;
		}
	}

	public bool MeasureIsAdditive
	{
		get
		{
			return _measureIsAdditive;
		}
		set
		{
			_measureIsAdditive = value;
		}
	}

	public string NavigationContext
	{
		get
		{
			return _navigationContext;
		}
		set
		{
			_navigationContext = value;
		}
	}

	public string ErrorMsg
	{
		get
		{
			return _errorMsg;
		}
		set
		{
			_errorMsg = value;
		}
	}

	public string ErrorDetails
	{
		get
		{
			return _errorDetails;
		}
		set
		{
			_errorDetails = value;
		}
	}

	public DecompRenderResultRecord()
	{
		_levels = new List<DecompRenderResultLevel>();
	}

	public void Validate()
	{
	}
}
