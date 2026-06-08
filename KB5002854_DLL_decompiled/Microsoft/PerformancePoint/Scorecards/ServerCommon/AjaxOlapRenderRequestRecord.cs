using System;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon;

[Serializable]
public sealed class AjaxOlapRenderRequestRecord
{
	private string _targetControlId = string.Empty;

	private string _targetControlType = string.Empty;

	private string _olapContextId = string.Empty;

	private int _height;

	private int _width;

	private string _reportLocation = string.Empty;

	private string _inputs = string.Empty;

	private string _navigationAction = string.Empty;

	private string _viewProperties = string.Empty;

	public string TargetControlId
	{
		get
		{
			return _targetControlId;
		}
		set
		{
			_targetControlId = value;
		}
	}

	public string TargetControlType
	{
		get
		{
			return _targetControlType;
		}
		set
		{
			_targetControlType = value;
		}
	}

	public string OlapContextId
	{
		get
		{
			return _olapContextId;
		}
		set
		{
			_olapContextId = value;
		}
	}

	public int Height
	{
		get
		{
			return _height;
		}
		set
		{
			_height = value;
		}
	}

	public int Width
	{
		get
		{
			return _width;
		}
		set
		{
			_width = value;
		}
	}

	public string ReportLocation
	{
		get
		{
			return _reportLocation;
		}
		set
		{
			_reportLocation = value;
		}
	}

	public string Inputs
	{
		get
		{
			return _inputs;
		}
		set
		{
			_inputs = value;
		}
	}

	public string NavigationAction
	{
		get
		{
			return _navigationAction;
		}
		set
		{
			_navigationAction = value;
		}
	}

	public string ViewProperties
	{
		get
		{
			return _viewProperties;
		}
		set
		{
			_viewProperties = value;
		}
	}
}
