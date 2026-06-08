using System;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon;

[Serializable]
public sealed class AjaxOlapMetadataRequestRecord
{
	private string _targetControlId = string.Empty;

	private string _targetControlType = string.Empty;

	private string _olapContextId = string.Empty;

	private string _metadataContextId = string.Empty;

	private string _reportLocation = string.Empty;

	private string _metadataAction = string.Empty;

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

	public string MetadataContextId
	{
		get
		{
			return _metadataContextId;
		}
		set
		{
			_metadataContextId = value;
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

	public string MetadataAction
	{
		get
		{
			return _metadataAction;
		}
		set
		{
			_metadataAction = value;
		}
	}
}
